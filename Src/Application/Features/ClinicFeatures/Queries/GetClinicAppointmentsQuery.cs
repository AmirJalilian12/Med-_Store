using Application.Contracts;
using Application.Dtos.Clinical;
using Application.Features.Clinical;
using Application.Wrappers;
using Domain.Entities.PatientCare;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.ClinicFeatures.Queries;

public sealed class GetClinicAppointmentsQuery : RequestParameterBasic, IRequest<PaginationResponse<ScheduledAppointmentDto>>
{
    public int? PatientId { get; set; }
    public int? ClinicianId { get; set; }
    public AppointmentStatus? Status { get; set; }
}

public sealed class GetClinicAppointmentsQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetClinicAppointmentsQuery, PaginationResponse<ScheduledAppointmentDto>>
{
    public Task<PaginationResponse<ScheduledAppointmentDto>> Handle(GetClinicAppointmentsQuery request, CancellationToken ct)
    {
        var search = request.Search?.Trim();
        var query = from appointment in unitOfWork.Active<Appointment>()
                    join clinician in unitOfWork.Context.Set<Clinician>().AsNoTracking() on appointment.ClinicianId equals clinician.Id
                    where (request.PatientId == null || appointment.PatientId == request.PatientId)
                       && (request.ClinicianId == null || clinician.Id == request.ClinicianId)
                       && (request.Status == null || appointment.Status == request.Status)
                       && (string.IsNullOrEmpty(search) || clinician.DisplayName.ToLower().Contains(search))
                    select new { Appointment = appointment, Clinician = clinician };
        var ordered = request.TypeSort == TypeSort.Asc
            ? query.OrderBy(x => x.Appointment.ScheduledStartsAt).ThenBy(x => x.Appointment.Id)
            : query.OrderByDescending(x => x.Appointment.ScheduledStartsAt).ThenByDescending(x => x.Appointment.Id);
        return ordered.Select(x => new ScheduledAppointmentDto(x.Appointment.PatientId,
            new AppointmentDto(x.Appointment.Id, x.Clinician.Id, x.Clinician.DisplayName, x.Appointment.Mode,
                x.Appointment.ScheduledStartsAt, x.Appointment.ScheduledEndsAt, x.Appointment.Status)))
            .ToClinicalPage(request, ct);
    }
}
