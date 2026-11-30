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

public sealed record RegisterEncounterBody(DateTimeOffset StartedAt, DateTimeOffset EndedAt);
public sealed record SignClinicalNoteBody(string Assessment, string? Plan, int? AmendsNoteId);
public sealed record RegisterSurgeryBody(int ProcedureDefinitionId, DateTimeOffset? ScheduledAt, DateTimeOffset? PerformedAt,
    string? FacilityName, string? OperativeReport);
public sealed record RegisterEncounterCommand(string Actor, int AppointmentId, RegisterEncounterBody Body) : IRequest<ClinicalCreatedDto>;
public sealed record SignClinicalNoteCommand(string Actor, int EncounterId, SignClinicalNoteBody Body) : IRequest<ClinicalCreatedDto>;
public sealed record RegisterSurgeryCommand(string Actor, int EncounterId, RegisterSurgeryBody Body) : IRequest<ClinicalCreatedDto>;

public sealed class RegisterEncounterCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<RegisterEncounterCommand, ClinicalCreatedDto>
{
    public async Task<ClinicalCreatedDto> Handle(RegisterEncounterCommand request, CancellationToken ct)
    {
        var now = DateTimeOffset.UtcNow;
        var body = request.Body;
        if (body.StartedAt == default || body.EndedAt < body.StartedAt || body.EndedAt > now)
            throw new BadRequestException("زمان ویزیت معتبر نیست.");
        await using var transaction = await unitOfWork.Context.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        var clinicianId = await unitOfWork.RequireClinicianId(request.Actor, ct);
        var appointment = await unitOfWork.Context.Set<Appointment>().SingleOrDefaultAsync(x => x.Id == request.AppointmentId
            && x.ClinicianId == clinicianId && !x.IsDelete, ct) ?? throw new NotFoundException("نوبت پیدا نشد.");
        if (appointment.Status != AppointmentStatus.Confirmed)
            throw new BadRequestException("فقط برای نوبت تأییدشده می‌توان ویزیت ثبت کرد.");
        var record = await (from patient in unitOfWork.Active<Patient>()
                            join medicalRecord in unitOfWork.Active<MedicalRecord>() on patient.Id equals medicalRecord.PatientId
                            where patient.Id == appointment.PatientId && medicalRecord.ClosedAt == null
                            select medicalRecord).SingleOrDefaultAsync(ct) ?? throw new NotFoundException("پروندهٔ باز بیمار پیدا نشد.");
        if (body.StartedAt < record.OpenedAt) throw new BadRequestException("زمان ویزیت پیش از افتتاح پرونده است.");
        var encounter = await unitOfWork.Repository<CareEncounter>().AddAsync(new()
        {
            MedicalRecordId = record.Id, AppointmentId = appointment.Id, ClinicianId = clinicianId, Mode = appointment.Mode,
            StartedAt = body.StartedAt, EndedAt = body.EndedAt, Status = EncounterStatus.Completed,
            Created = now.UtcDateTime, CreatedBy = clinicianId
        }, ct);
        appointment.Status = AppointmentStatus.Completed;
        appointment.LastModified = now.UtcDateTime;
        appointment.LastModifiedBy = clinicianId;
        unitOfWork.Audit(record.Id, request.Actor, RecordAccessAction.Create);
        await unitOfWork.Save(ct);
        await transaction.CommitAsync(ct);
        return new(encounter.Id);
    }
}

public sealed class SignClinicalNoteCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<SignClinicalNoteCommand, ClinicalCreatedDto>
{
    public async Task<ClinicalCreatedDto> Handle(SignClinicalNoteCommand request, CancellationToken ct)
    {
        var clinicianId = await unitOfWork.RequireClinicianId(request.Actor, ct);
        var encounter = await unitOfWork.RequireEncounter(request.EncounterId, clinicianId, ct);
        var body = request.Body;
        if (body.AmendsNoteId is { } amends && !await unitOfWork.Active<ClinicalNote>().AnyAsync(x => x.Id == amends
                && x.CareEncounterId == encounter.Id && x.SignedAt != null, ct))
            throw new NotFoundException("یادداشت امضاشدهٔ مربوط به این ویزیت پیدا نشد.");
        var now = DateTimeOffset.UtcNow;
        var note = await unitOfWork.Repository<ClinicalNote>().AddAsync(new()
        {
            CareEncounterId = encounter.Id, AuthorClinicianId = clinicianId, AmendsNoteId = body.AmendsNoteId,
            Assessment = Required(body.Assessment, 12000, "ارزیابی"), Plan = Optional(body.Plan, 12000, "برنامهٔ درمانی"),
            SignedAt = now, Created = now.UtcDateTime, CreatedBy = clinicianId
        }, ct);
        unitOfWork.Audit(encounter.MedicalRecordId, request.Actor, RecordAccessAction.Create);
        await unitOfWork.Save(ct);
        return new(note.Id);
    }
}

public sealed class RegisterSurgeryCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<RegisterSurgeryCommand, ClinicalCreatedDto>
{
    public async Task<ClinicalCreatedDto> Handle(RegisterSurgeryCommand request, CancellationToken ct)
    {
        var clinicianId = await unitOfWork.RequireClinicianId(request.Actor, ct);
        var encounter = await unitOfWork.RequireEncounter(request.EncounterId, clinicianId, ct);
        var body = request.Body;
        var now = DateTimeOffset.UtcNow;
        if (body.ScheduledAt is null && body.PerformedAt is null || body.PerformedAt > now || body.PerformedAt < encounter.StartedAt)
            throw new BadRequestException("زمان عمل معتبر نیست.");
        if (!await unitOfWork.Active<ProcedureDefinition>().AnyAsync(x => x.Id == body.ProcedureDefinitionId, ct))
            throw new NotFoundException("نوع عمل پیدا نشد.");
        var surgery = await unitOfWork.Repository<SurgicalCase>().AddAsync(new()
        {
            MedicalRecordId = encounter.MedicalRecordId, CareEncounterId = encounter.Id, SurgeonId = clinicianId,
            ProcedureDefinitionId = body.ProcedureDefinitionId, ScheduledAt = body.ScheduledAt, PerformedAt = body.PerformedAt,
            Status = body.PerformedAt is null ? SurgeryStatus.Planned : SurgeryStatus.Performed,
            FacilityName = Optional(body.FacilityName, 200, "محل عمل"), OperativeReport = Optional(body.OperativeReport, 24000, "گزارش عمل"),
            Created = now.UtcDateTime, CreatedBy = clinicianId
        }, ct);
        unitOfWork.Audit(encounter.MedicalRecordId, request.Actor, RecordAccessAction.Create);
        await unitOfWork.Save(ct);
        return new(surgery.Id);
    }
}

internal static class ClinicalOwnership
{
    public static async Task<CareEncounter> RequireEncounter(this IUnitOfWork unitOfWork, int id, int clinicianId, CancellationToken ct)
    {
        return await (from encounter in unitOfWork.Active<CareEncounter>()
                      join record in unitOfWork.Active<MedicalRecord>() on encounter.MedicalRecordId equals record.Id
                      join patient in unitOfWork.Active<Patient>() on record.PatientId equals patient.Id
                      where encounter.Id == id && encounter.ClinicianId == clinicianId && record.ClosedAt == null
                         && encounter.Status != EncounterStatus.EnteredInError
                      select encounter).SingleOrDefaultAsync(ct) ?? throw new NotFoundException("ویزیت در دسترس نیست.");
    }

    public static async Task<SurgicalCase> RequireSurgery(this IUnitOfWork unitOfWork, int id, int clinicianId, CancellationToken ct)
    {
        return await (from surgery in unitOfWork.Active<SurgicalCase>()
                      join record in unitOfWork.Active<MedicalRecord>() on surgery.MedicalRecordId equals record.Id
                      join patient in unitOfWork.Active<Patient>() on record.PatientId equals patient.Id
                      where surgery.Id == id && surgery.SurgeonId == clinicianId && record.ClosedAt == null
                         && surgery.Status != SurgeryStatus.Cancelled
                      select surgery).SingleOrDefaultAsync(ct) ?? throw new NotFoundException("عمل در دسترس نیست.");
    }
}
