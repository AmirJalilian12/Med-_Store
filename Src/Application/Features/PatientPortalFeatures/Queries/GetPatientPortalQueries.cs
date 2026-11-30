using Application.Contracts;
using Application.Dtos.Clinical;
using Application.Features.Clinical;
using Application.Wrappers;
using Domain.Entities.PatientCare;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.PatientPortalFeatures.Queries;

public sealed class PatientPortalParameters : RequestParameterBasic { }
public sealed record GetMyAppointmentsQuery(string AccountId, PatientPortalParameters Parameters)
    : IRequest<PaginationResponse<AppointmentDto>>;
public sealed record GetMyPrescriptionsQuery(string AccountId, PatientPortalParameters Parameters)
    : IRequest<PaginationResponse<PortalPrescriptionDto>>;
public sealed record GetMyCareInstructionsQuery(string AccountId, PatientPortalParameters Parameters)
    : IRequest<PaginationResponse<PortalInstructionDto>>;

public sealed class GetMyAppointmentsQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetMyAppointmentsQuery, PaginationResponse<AppointmentDto>>
{
    public async Task<PaginationResponse<AppointmentDto>> Handle(GetMyAppointmentsQuery request, CancellationToken ct)
    {
        var patientId = await unitOfWork.RequirePatientId(request.AccountId, ct);
        var search = request.Parameters.Search?.Trim();
        var query = from appointment in unitOfWork.Active<Appointment>()
                    join clinician in unitOfWork.Context.Set<Clinician>().AsNoTracking()
                      on appointment.ClinicianId equals clinician.Id
                    where appointment.PatientId == patientId
                        && (string.IsNullOrEmpty(search) || clinician.DisplayName.ToLower().Contains(search))
                    select new { Appointment = appointment, Clinician = clinician };
        var ordered = request.Parameters.TypeSort == TypeSort.Asc
            ? query.OrderBy(x => x.Appointment.ScheduledStartsAt).ThenBy(x => x.Appointment.Id)
            : query.OrderByDescending(x => x.Appointment.ScheduledStartsAt).ThenByDescending(x => x.Appointment.Id);
        return await ordered.Select(x => new AppointmentDto(x.Appointment.Id, x.Clinician.Id, x.Clinician.DisplayName,
            x.Appointment.Mode, x.Appointment.ScheduledStartsAt, x.Appointment.ScheduledEndsAt, x.Appointment.Status))
            .ToClinicalPage(request.Parameters, ct);
    }
}

public sealed class GetMyPrescriptionsQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetMyPrescriptionsQuery, PaginationResponse<PortalPrescriptionDto>>
{
    public async Task<PaginationResponse<PortalPrescriptionDto>> Handle(GetMyPrescriptionsQuery request, CancellationToken ct)
    {
        var patientId = await unitOfWork.RequirePatientId(request.AccountId, ct);
        var recordId = await unitOfWork.Active<MedicalRecord>().Where(r => r.PatientId == patientId).Select(r => r.Id)
            .SingleOrDefaultAsync(ct);
        var now = DateTimeOffset.UtcNow;
        var query = from prescription in unitOfWork.Active<Prescription>()
                    join encounter in unitOfWork.Active<CareEncounter>() on prescription.CareEncounterId equals encounter.Id
                    where encounter.MedicalRecordId == recordId && recordId > 0
                        && encounter.Status != EncounterStatus.EnteredInError
                        && prescription.Status == PrescriptionStatus.Issued && prescription.CancelledAt == null
                        && prescription.IssuedAt != null && prescription.SharedWithPatientAt != null
                        && prescription.SharedWithPatientAt >= prescription.IssuedAt && prescription.SharedWithPatientAt <= now
                    select prescription;
        var ordered = request.Parameters.TypeSort == TypeSort.Asc
            ? query.OrderBy(x => x.IssuedAt).ThenBy(x => x.Id)
            : query.OrderByDescending(x => x.IssuedAt).ThenByDescending(x => x.Id);
        var page = await ordered.Select(p => new PortalPrescriptionDto(p.Id, p.IssuedAt!.Value,
            p.Items.Where(x => !x.IsDelete).OrderBy(x => x.Id).Select(x => new PrescriptionItemDto(
                x.MedicationDisplayName, x.StrengthAtIssue, x.DoseAmount, x.DoseUnit, x.AdministrationRoute,
                x.Frequency, x.StartsOn, x.EndsOn, x.Directions)).ToList())).ToClinicalPage(request.Parameters, ct);
        if (page.Count > 0)
        {
            unitOfWork.Audit(recordId, request.AccountId, RecordAccessAction.View);
            await unitOfWork.Save(ct);
        }
        return page;
    }
}

public sealed class GetMyCareInstructionsQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetMyCareInstructionsQuery, PaginationResponse<PortalInstructionDto>>
{
    public async Task<PaginationResponse<PortalInstructionDto>> Handle(GetMyCareInstructionsQuery request, CancellationToken ct)
    {
        var patientId = await unitOfWork.RequirePatientId(request.AccountId, ct);
        var recordId = await unitOfWork.Active<MedicalRecord>().Where(r => r.PatientId == patientId).Select(r => r.Id)
            .SingleOrDefaultAsync(ct);
        var now = DateTimeOffset.UtcNow;
        var search = request.Parameters.Search?.Trim();
        var query = from instruction in unitOfWork.Active<PatientCareInstruction>()
                    join surgery in unitOfWork.Active<SurgicalCase>() on instruction.SurgicalCaseId equals surgery.Id
                    where surgery.MedicalRecordId == recordId && recordId > 0 && surgery.Status != SurgeryStatus.Cancelled
                        && instruction.WithdrawnAt == null && instruction.IssuedAt != null
                        && instruction.SharedWithPatientAt != null && instruction.SharedWithPatientAt >= instruction.IssuedAt
                        && instruction.SharedWithPatientAt <= now
                        && (string.IsNullOrEmpty(search) || instruction.Title.ToLower().Contains(search))
                    select instruction;
        var ordered = request.Parameters.TypeSort == TypeSort.Asc
            ? query.OrderBy(x => x.IssuedAt).ThenBy(x => x.Id)
            : query.OrderByDescending(x => x.IssuedAt).ThenByDescending(x => x.Id);
        var page = await ordered.Select(x => new PortalInstructionDto(x.Id, x.Stage, x.Title, x.Instructions,
            x.IssuedAt!.Value, x.AcknowledgedAt)).ToClinicalPage(request.Parameters, ct);
        if (page.Count > 0)
        {
            unitOfWork.Audit(recordId, request.AccountId, RecordAccessAction.View);
            await unitOfWork.Save(ct);
        }
        return page;
    }
}
