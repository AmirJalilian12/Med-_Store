using System.Data;
using Application.Contracts;
using Application.Dtos.Clinical;
using Application.Features.Clinical;
using Domain.Entities.PatientCare;
using Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.ClinicFeatures.Commands;

public sealed record ScheduleAppointmentBody(int PatientId, int ClinicianId, VisitMode Mode,
    DateTimeOffset StartsAt, DateTimeOffset EndsAt);
public sealed record CancellationBody(string Reason);
public sealed record ScheduleAppointmentCommand(string ActorAccountId, ScheduleAppointmentBody Body) : IRequest<ScheduledAppointmentDto>;
public sealed record CancelAppointmentCommand(string ActorAccountId, int AppointmentId, CancellationBody Body) : IRequest;

public sealed class ScheduleAppointmentCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<ScheduleAppointmentCommand, ScheduledAppointmentDto>
{
    public async Task<ScheduledAppointmentDto> Handle(ScheduleAppointmentCommand request, CancellationToken ct)
    {
        var body = request.Body;
        var now = DateTimeOffset.UtcNow;
        if (!Enum.IsDefined(body.Mode) || body.StartsAt < now || body.EndsAt <= body.StartsAt)
            throw new BadRequestException("شیوهٔ ویزیت یا بازهٔ زمانی نوبت معتبر نیست.");

        // Protect the overlap check and insert from concurrent scheduling requests.
        await using var transaction = await unitOfWork.Context.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        var record = await (from patient in unitOfWork.Active<Patient>()
                            join medicalRecord in unitOfWork.Active<MedicalRecord>() on patient.Id equals medicalRecord.PatientId
                            where patient.Id == body.PatientId && medicalRecord.ClosedAt == null
                            select medicalRecord).SingleOrDefaultAsync(ct) ?? throw new NotFoundException("پروندهٔ باز بیمار پیدا نشد.");
        var clinician = await unitOfWork.Active<Clinician>().SingleOrDefaultAsync(x => x.Id == body.ClinicianId, ct)
            ?? throw new NotFoundException("پزشک پیدا نشد.");
        var repository = unitOfWork.Repository<Appointment>();
        if (await repository.AnyAsync(x => !x.IsDelete && (x.PatientId == body.PatientId || x.ClinicianId == body.ClinicianId)
            && (x.Status == AppointmentStatus.Requested || x.Status == AppointmentStatus.Confirmed)
            && x.ScheduledStartsAt < body.EndsAt && x.ScheduledEndsAt > body.StartsAt, ct))
            throw new BadRequestException("بازهٔ انتخابی با نوبت دیگری هم‌پوشانی دارد.");

        var appointment = await repository.AddAsync(new()
        {
            PatientId = body.PatientId, ClinicianId = clinician.Id, Mode = body.Mode,
            ScheduledStartsAt = body.StartsAt, ScheduledEndsAt = body.EndsAt, Status = AppointmentStatus.Confirmed,
            Created = now.UtcDateTime
        }, ct);
        unitOfWork.Audit(record.Id, request.ActorAccountId, RecordAccessAction.Create);
        await unitOfWork.Save(ct);
        await transaction.CommitAsync(ct);
        return new(body.PatientId, new(appointment.Id, clinician.Id, clinician.DisplayName, appointment.Mode,
            appointment.ScheduledStartsAt, appointment.ScheduledEndsAt, appointment.Status));
    }
}

public sealed class CancelAppointmentCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CancelAppointmentCommand>
{
    public async Task Handle(CancelAppointmentCommand request, CancellationToken ct)
    {
        var reason = ClinicalFeatureSupport.Required(request.Body.Reason, 1000, "دلیل لغو");
        await using var transaction = await unitOfWork.Context.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        var appointment = await unitOfWork.Context.Set<Appointment>().SingleOrDefaultAsync(x => x.Id == request.AppointmentId && !x.IsDelete, ct)
            ?? throw new NotFoundException("نوبت پیدا نشد.");
        if (appointment.Status == AppointmentStatus.Cancelled) return;
        if (appointment.Status is not (AppointmentStatus.Confirmed or AppointmentStatus.Requested) ||
            await unitOfWork.Active<CareEncounter>().AnyAsync(x => x.AppointmentId == appointment.Id, ct))
            throw new BadRequestException("این نوبت قابل لغو نیست.");
        var recordId = await unitOfWork.Active<MedicalRecord>().Where(x => x.PatientId == appointment.PatientId)
            .Select(x => x.Id).SingleOrDefaultAsync(ct);
        if (recordId <= 0) throw new NotFoundException("پرونده پیدا نشد.");
        appointment.Status = AppointmentStatus.Cancelled;
        appointment.CancellationReason = reason;
        appointment.LastModified = DateTime.UtcNow;
        unitOfWork.Audit(recordId, request.ActorAccountId, RecordAccessAction.Update);
        await unitOfWork.Save(ct);
        await transaction.CommitAsync(ct);
    }
}
