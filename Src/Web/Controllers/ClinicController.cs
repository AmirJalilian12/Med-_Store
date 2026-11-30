using System.ComponentModel.DataAnnotations;
using Application.Dtos.Clinical;
using Application.Features.ClinicFeatures.Commands;
using Application.Features.ClinicFeatures.Queries;
using Application.Wrappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Common;

namespace Web.Controllers;

[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class ClinicController : BaseApiController
{
    private string AccountId => User.FindFirst("sub")!.Value;

    [Authorize(Policy = ClinicalAuthorization.Scheduling)]
    [HttpPost("patients")]
    public async Task<ActionResult<IntakeDto>> OpenMedicalRecord(PatientIntakeBody body, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, await Mediator.Send(new OpenMedicalRecordCommand(AccountId, body), ct));

    [Authorize(Policy = ClinicalAuthorization.AccountLinking)]
    [HttpPost("patients/{patientId:int}/account-invitation")]
    public async Task<ActionResult<PatientAccountInvitationDto>> IssuePatientAccountInvitation(
        int patientId, IssuePatientAccountInvitationBody body, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created,
            await Mediator.Send(new IssuePatientAccountInvitationCommand(patientId, AccountId, body), ct));

    [Authorize(Policy = ClinicalAuthorization.ClinicAdministration)]
    [HttpPost("clinicians")]
    public async Task<ActionResult<ClinicalCreatedDto>> CreateClinician(CreateClinicianBody body, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, await Mediator.Send(new CreateClinicianCommand(body), ct));

    [Authorize(Policy = ClinicalAuthorization.Scheduling)]
    [HttpGet("appointments")]
    public async Task<ActionResult<PaginationResponse<ScheduledAppointmentDto>>> GetAppointments(
        [FromQuery] GetClinicAppointmentsQuery query, CancellationToken ct) => Ok(await Mediator.Send(query, ct));

    [Authorize(Policy = ClinicalAuthorization.Scheduling)]
    [HttpPost("appointments")]
    public async Task<ActionResult<ScheduledAppointmentDto>> ScheduleAppointment(ScheduleAppointmentBody body, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, await Mediator.Send(new ScheduleAppointmentCommand(AccountId, body), ct));

    [Authorize(Policy = ClinicalAuthorization.Scheduling)]
    [HttpPost("appointments/{appointmentId:int}/cancel")]
    public async Task<IActionResult> CancelAppointment(int appointmentId, CancellationBody body, CancellationToken ct)
    {
        await Mediator.Send(new CancelAppointmentCommand(AccountId, appointmentId, body), ct);
        return NoContent();
    }

    [Authorize(Policy = ClinicalAuthorization.ClinicalCare)]
    [HttpPost("appointments/{appointmentId:int}/encounters")]
    public async Task<ActionResult<ClinicalCreatedDto>> RegisterEncounter(int appointmentId, RegisterEncounterBody body, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, await Mediator.Send(new RegisterEncounterCommand(AccountId, appointmentId, body), ct));

    [Authorize(Policy = ClinicalAuthorization.ClinicalCare)]
    [HttpPost("encounters/{encounterId:int}/notes")]
    public async Task<ActionResult<ClinicalCreatedDto>> SignClinicalNote(int encounterId, SignClinicalNoteBody body, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, await Mediator.Send(new SignClinicalNoteCommand(AccountId, encounterId, body), ct));

    [Authorize(Policy = ClinicalAuthorization.ClinicalCare)]
    [HttpPost("encounters/{encounterId:int}/surgeries")]
    public async Task<ActionResult<ClinicalCreatedDto>> RegisterSurgery(int encounterId, RegisterSurgeryBody body, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, await Mediator.Send(new RegisterSurgeryCommand(AccountId, encounterId, body), ct));

    [Authorize(Policy = ClinicalAuthorization.ClinicalCare)]
    [HttpPost("encounters/{encounterId:int}/prescriptions")]
    public async Task<ActionResult<ClinicalCreatedDto>> IssuePrescription(int encounterId, IssuePrescriptionBody body, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, await Mediator.Send(new IssuePrescriptionCommand(AccountId, encounterId, body), ct));

    [Authorize(Policy = ClinicalAuthorization.ClinicalCare)]
    [HttpPost("surgeries/{surgeryId:int}/instructions")]
    public async Task<ActionResult<ClinicalCreatedDto>> IssueInstruction(int surgeryId, IssueInstructionBody body, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, await Mediator.Send(new IssueInstructionCommand(AccountId, surgeryId, body), ct));

    [Authorize(Policy = ClinicalAuthorization.ClinicalCare)]
    [HttpPut("prescriptions/{prescriptionId:int}/patient-sharing")]
    public async Task<IActionResult> SetPrescriptionSharing(int prescriptionId, PatientSharingBody body, CancellationToken ct)
    {
        await Mediator.Send(new SetPrescriptionSharingCommand(AccountId, prescriptionId, body.Share!.Value), ct);
        return NoContent();
    }

    [Authorize(Policy = ClinicalAuthorization.ClinicalCare)]
    [HttpPut("instructions/{instructionId:int}/patient-sharing")]
    public async Task<IActionResult> SetInstructionSharing(int instructionId, PatientSharingBody body, CancellationToken ct)
    {
        await Mediator.Send(new SetInstructionSharingCommand(AccountId, instructionId, body.Share!.Value), ct);
        return NoContent();
    }

    [Authorize(Policy = ClinicalAuthorization.ClinicAdministration)]
    [HttpPost("reference/conditions")]
    public async Task<ActionResult<ClinicalCreatedDto>> CreateConditionDefinition(TerminologyBody body, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, await Mediator.Send(new CreateConditionDefinitionCommand(body), ct));

    [Authorize(Policy = ClinicalAuthorization.ClinicAdministration)]
    [HttpPost("reference/procedures")]
    public async Task<ActionResult<ClinicalCreatedDto>> CreateProcedureDefinition(TerminologyBody body, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, await Mediator.Send(new CreateProcedureDefinitionCommand(body), ct));

    [Authorize(Policy = ClinicalAuthorization.ClinicAdministration)]
    [HttpPost("reference/medications")]
    public async Task<ActionResult<ClinicalCreatedDto>> CreateMedication(MedicationBody body, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, await Mediator.Send(new CreateMedicationCommand(body), ct));
}

public sealed record PatientSharingBody([Required] bool? Share);
