using Domain.Entities.BaseEntities;

namespace Domain.Entities.PatientCare;

public enum SurgeryStatus
{
    Planned = 1,
    Performed = 2,
    Cancelled = 3
}

public enum PerioperativeStage
{
    BeforeSurgery = 1,
    AfterSurgery = 2,
    FollowUp = 3
}

public sealed class SurgicalCase : BaseAuditableEntity
{
    public required int MedicalRecordId { get; init; }
    public int? CareEncounterId { get; init; }
    public required int ProcedureDefinitionId { get; init; }
    public required int SurgeonId { get; init; }
    public DateTimeOffset? ScheduledAt { get; set; }
    public DateTimeOffset? PerformedAt { get; set; }
    public SurgeryStatus Status { get; set; } = SurgeryStatus.Planned;
    public string? OperativeReport { get; set; }
    public string? FacilityName { get; set; }
}

public sealed class PatientCareInstruction : BaseAuditableEntity
{
    public required int SurgicalCaseId { get; init; }
    public required int AuthorClinicianId { get; init; }
    public int? SourceEducationalRevisionId { get; init; }
    public required PerioperativeStage Stage { get; init; }
    public required string Title { get; set; }
    // Retain the exact advice issued; editing a public article must not change it.
    public required string Instructions { get; set; }
    public DateTimeOffset? IssuedAt { get; set; }
    public DateTimeOffset? AcknowledgedAt { get; set; }
    public DateTimeOffset? WithdrawnAt { get; set; }
    public DateTimeOffset? SharedWithPatientAt { get; private set; }

    public bool IsEligibleForPatientPortal() =>
        !IsDelete && WithdrawnAt is null && IssuedAt is { } issuedAt &&
        SharedWithPatientAt is { } sharedAt && sharedAt >= issuedAt;

    public void ShareWithPatient(DateTimeOffset sharedAt)
    {
        if (IsDelete || WithdrawnAt is not null || IssuedAt is not { } issuedAt || sharedAt < issuedAt)
            throw new InvalidOperationException("Only a current, issued instruction can be shared.");

        SharedWithPatientAt ??= sharedAt;
    }

    public void StopSharingWithPatient() => SharedWithPatientAt = null;
}
