using System.Data;
using Application.Contracts;
using Application.Dtos.Clinical;
using Application.Features.Clinical;
using Domain.Entities.ClinicalReference;
using Domain.Entities.PatientCare;
using Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using static Application.Features.Clinical.ClinicalFeatureSupport;

namespace Application.Features.ClinicFeatures.Commands;

public sealed record PrescriptionItemBody(int MedicationId, decimal? DoseAmount, string? DoseUnit, string? Route,
    string? Frequency, DateOnly? StartsOn, DateOnly? EndsOn, string Directions);
public sealed record IssuePrescriptionBody(IReadOnlyList<PrescriptionItemBody> Items);
public sealed record IssueInstructionBody(PerioperativeStage Stage, string Title, string Instructions);
public sealed record IssuePrescriptionCommand(string Actor, int EncounterId, IssuePrescriptionBody Body) : IRequest<ClinicalCreatedDto>;
public sealed record IssueInstructionCommand(string Actor, int SurgeryId, IssueInstructionBody Body) : IRequest<ClinicalCreatedDto>;
public sealed record SetPrescriptionSharingCommand(string Actor, int PrescriptionId, bool Share) : IRequest;
public sealed record SetInstructionSharingCommand(string Actor, int InstructionId, bool Share) : IRequest;

public sealed class IssuePrescriptionCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<IssuePrescriptionCommand, ClinicalCreatedDto>
{
    public async Task<ClinicalCreatedDto> Handle(IssuePrescriptionCommand request, CancellationToken ct)
    {
        if (request.Body.Items is not { Count: > 0 and <= 50 } items || items.Any(i => i is null))
            throw new BadRequestException("نسخه باید بین ۱ تا ۵۰ قلم داشته باشد.");
        var clinicianId = await unitOfWork.RequireClinicianId(request.Actor, ct);
        var encounter = await unitOfWork.RequireEncounter(request.EncounterId, clinicianId, ct);
        var medicationIds = items.Select(x => x.MedicationId).Distinct().ToArray();
        var medications = await unitOfWork.Active<Medication>().Where(x => medicationIds.Contains(x.Id)).ToDictionaryAsync(x => x.Id, ct);
        if (medicationIds.Length != medications.Count) throw new BadRequestException("داروی نامعتبر در نسخه وجود دارد.");
        var now = DateTimeOffset.UtcNow;
        var prescription = new Prescription
        {
            CareEncounterId = encounter.Id, PrescriberClinicianId = clinicianId, Status = PrescriptionStatus.Issued,
            IssuedAt = now, Created = now.UtcDateTime, CreatedBy = clinicianId
        };
        foreach (var item in items)
        {
            if (item.DoseAmount is { } dose && (dose <= 0 || dose >= 1_000_000_000_000m || decimal.Round(dose, 6) != dose
                    || string.IsNullOrWhiteSpace(item.DoseUnit)) || item.StartsOn > item.EndsOn)
                throw new BadRequestException("مقدار، واحد یا تاریخ مصرف معتبر نیست.");
            var medication = medications[item.MedicationId];
            prescription.Items.Add(new()
            {
                PrescriptionId = 0, MedicationId = medication.Id, MedicationDisplayName = medication.BrandName ?? medication.GenericName,
                StrengthAtIssue = medication.Strength, DoseAmount = item.DoseAmount, DoseUnit = Optional(item.DoseUnit, 50, "واحد مصرف"),
                AdministrationRoute = Optional(item.Route, 100, "روش مصرف"), Frequency = Optional(item.Frequency, 200, "دفعات مصرف"),
                StartsOn = item.StartsOn, EndsOn = item.EndsOn, Directions = Required(item.Directions, 8000, "دستور مصرف"),
                Created = now.UtcDateTime, CreatedBy = clinicianId
            });
        }
        await unitOfWork.Repository<Prescription>().AddAsync(prescription, ct);
        unitOfWork.Audit(encounter.MedicalRecordId, request.Actor, RecordAccessAction.Create);
        await unitOfWork.Save(ct);
        return new(prescription.Id);
    }
}

public sealed class IssueInstructionCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<IssueInstructionCommand, ClinicalCreatedDto>
{
    public async Task<ClinicalCreatedDto> Handle(IssueInstructionCommand request, CancellationToken ct)
    {
        if (!Enum.IsDefined(request.Body.Stage)) throw new BadRequestException("مرحلهٔ مراقبت معتبر نیست.");
        var clinicianId = await unitOfWork.RequireClinicianId(request.Actor, ct);
        var surgery = await unitOfWork.RequireSurgery(request.SurgeryId, clinicianId, ct);
        var now = DateTimeOffset.UtcNow;
        var instruction = await unitOfWork.Repository<PatientCareInstruction>().AddAsync(new()
        {
            SurgicalCaseId = surgery.Id, AuthorClinicianId = clinicianId, Stage = request.Body.Stage,
            Title = Required(request.Body.Title, 200, "عنوان"), Instructions = Required(request.Body.Instructions, 24000, "دستور مراقبت"),
            IssuedAt = now, Created = now.UtcDateTime, CreatedBy = clinicianId
        }, ct);
        unitOfWork.Audit(surgery.MedicalRecordId, request.Actor, RecordAccessAction.Create);
        await unitOfWork.Save(ct);
        return new(instruction.Id);
    }
}

public sealed class SetPrescriptionSharingCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<SetPrescriptionSharingCommand>
{
    public async Task Handle(SetPrescriptionSharingCommand request, CancellationToken ct)
    {
        await using var transaction = await unitOfWork.Context.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        var clinicianId = await unitOfWork.RequireClinicianId(request.Actor, ct);
        var prescription = await unitOfWork.Context.Set<Prescription>().SingleOrDefaultAsync(x => x.Id == request.PrescriptionId
            && x.PrescriberClinicianId == clinicianId && !x.IsDelete, ct) ?? throw new NotFoundException("نسخه پیدا نشد.");
        var encounter = await unitOfWork.RequireEncounter(prescription.CareEncounterId, clinicianId, ct);
        if ((prescription.SharedWithPatientAt != null) == request.Share) return;
        var now = DateTimeOffset.UtcNow;
        if (request.Share)
        {
            if (prescription.Status != PrescriptionStatus.Issued || prescription.CancelledAt != null || prescription.IssuedAt is not { } issued
                || issued > now || !await unitOfWork.Active<PrescriptionItem>().AnyAsync(x => x.PrescriptionId == prescription.Id, ct))
                throw new BadRequestException("فقط نسخهٔ صادرشده، لغونشده و دارای قلم را می‌توان به اشتراک گذاشت.");
            prescription.ShareWithPatient(now);
        }
        else prescription.StopSharingWithPatient();
        prescription.LastModified = now.UtcDateTime;
        prescription.LastModifiedBy = clinicianId;
        unitOfWork.Audit(encounter.MedicalRecordId, request.Actor, request.Share ? RecordAccessAction.Share : RecordAccessAction.StopSharing);
        await unitOfWork.Save(ct);
        await transaction.CommitAsync(ct);
    }
}

public sealed class SetInstructionSharingCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<SetInstructionSharingCommand>
{
    public async Task Handle(SetInstructionSharingCommand request, CancellationToken ct)
    {
        await using var transaction = await unitOfWork.Context.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        var clinicianId = await unitOfWork.RequireClinicianId(request.Actor, ct);
        var instruction = await unitOfWork.Context.Set<PatientCareInstruction>().SingleOrDefaultAsync(x => x.Id == request.InstructionId
            && x.AuthorClinicianId == clinicianId && !x.IsDelete, ct) ?? throw new NotFoundException("دستور مراقبت پیدا نشد.");
        var surgery = await unitOfWork.RequireSurgery(instruction.SurgicalCaseId, clinicianId, ct);
        if ((instruction.SharedWithPatientAt != null) == request.Share) return;
        var now = DateTimeOffset.UtcNow;
        if (request.Share)
        {
            if (instruction.WithdrawnAt != null || instruction.IssuedAt is not { } issued || issued > now)
                throw new BadRequestException("فقط دستور صادرشده را می‌توان به اشتراک گذاشت.");
            instruction.ShareWithPatient(now);
        }
        else instruction.StopSharingWithPatient();
        instruction.LastModified = now.UtcDateTime;
        instruction.LastModifiedBy = clinicianId;
        unitOfWork.Audit(surgery.MedicalRecordId, request.Actor, request.Share ? RecordAccessAction.Share : RecordAccessAction.StopSharing);
        await unitOfWork.Save(ct);
        await transaction.CommitAsync(ct);
    }
}
