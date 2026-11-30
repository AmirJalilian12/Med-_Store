using Application.Dtos.Clinical;
using Application.Features.ClinicFeatures.Commands;
using Application.Features.PatientPortalFeatures.Queries;
using Application.Wrappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Common;

namespace Web.Controllers;

[Authorize(Policy = ClinicalAuthorization.PatientPortal)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class PatientPortalController : BaseApiController
{
    private string AccountId => User.FindFirst("sub")!.Value;

    [HttpPost("account-invitation/redeem")]
    public async Task<IActionResult> RedeemAccountInvitation(RedeemPatientAccountInvitationBody body, CancellationToken ct)
    {
        await Mediator.Send(new RedeemPatientAccountInvitationCommand(AccountId, body), ct);
        return NoContent();
    }

    [HttpGet("appointments")]
    public async Task<ActionResult<PaginationResponse<AppointmentDto>>> GetAppointments(
        [FromQuery] PatientPortalParameters parameters, CancellationToken ct) =>
        Ok(await Mediator.Send(new GetMyAppointmentsQuery(AccountId, parameters), ct));

    [HttpGet("prescriptions")]
    public async Task<ActionResult<PaginationResponse<PortalPrescriptionDto>>> GetPrescriptions(
        [FromQuery] PatientPortalParameters parameters, CancellationToken ct) =>
        Ok(await Mediator.Send(new GetMyPrescriptionsQuery(AccountId, parameters), ct));

    [HttpGet("care-instructions")]
    public async Task<ActionResult<PaginationResponse<PortalInstructionDto>>> GetCareInstructions(
        [FromQuery] PatientPortalParameters parameters, CancellationToken ct) =>
        Ok(await Mediator.Send(new GetMyCareInstructionsQuery(AccountId, parameters), ct));
}
