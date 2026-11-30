using Domain.Entities.BaseEntities;

namespace Domain.Entities.PatientCare;

public enum PrescriptionStatus
{
    Draft = 1,
    Issued = 2,
    Cancelled = 3
}

public sealed class Prescription : BaseAuditableEntity
{
    public required int CareEncounterId { get; init; }
    public required int PrescriberClinicianId { get; init; }
    public PrescriptionStatus Status { get; set; } = PrescriptionStatus.Draft;
    public DateTimeOffset? IssuedAt { get; set; }
    public DateTimeOffset? CancelledAt { get; set; }
    public string? CancellationReason { get; set; }
    public DateTimeOffset? SharedWithPatientAt { get; private set; }
    public ICollection<PrescriptionItem> Items { get; } = new List<PrescriptionItem>();

    public bool IsEligibleForPatientPortal() =>
        !IsDelete && Status == PrescriptionStatus.Issued && CancelledAt is null &&
        IssuedAt is { } issuedAt && SharedWithPatientAt is { } sharedAt && sharedAt >= issuedAt;

    public void ShareWithPatient(DateTimeOffset sharedAt)
    {
        if (IsDelete || Status != PrescriptionStatus.Issued || CancelledAt is not null ||
            IssuedAt is not { } issuedAt || sharedAt < issuedAt)
            throw new InvalidOperationException("Only a current, issued prescription can be shared.");

        SharedWithPatientAt ??= sharedAt;
    }

    public void StopSharingWithPatient() => SharedWithPatientAt = null;
}

public sealed class PrescriptionItem : BaseAuditableEntity
{
    public required int PrescriptionId { get; init; }
    public required int MedicationId { get; init; }
    // Snapshot the prescribed description when the prescription is issued.
    public required string MedicationDisplayName { get; set; }
    public string? StrengthAtIssue { get; set; }
    public decimal? DoseAmount { get; set; }
    public string? DoseUnit { get; set; }
    public string? AdministrationRoute { get; set; }
    public string? Frequency { get; set; }
    public DateOnly? StartsOn { get; set; }
    public DateOnly? EndsOn { get; set; }
    public required string Directions { get; set; }
}
