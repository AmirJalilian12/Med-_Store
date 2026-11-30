using Domain.Entities.BaseEntities;

namespace Domain.Entities.PatientCare;

public sealed class Patient : BaseAuditableEntity
{
    public required string GivenName { get; set; }
    public required string FamilyName { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? PhoneNumber { get; set; }
    public string? AccountId { get; private set; }

    // Call only after the application verifies the account holder's identity.
    public void LinkVerifiedAccount(string accountId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accountId);
        if (AccountId is not null && !string.Equals(AccountId, accountId, StringComparison.Ordinal))
            throw new InvalidOperationException("This patient is already linked to a different account.");

        AccountId = accountId;
    }
}

public sealed class Clinician : BaseAuditableEntity
{
    public required string DisplayName { get; set; }
    public string? ProfessionalRegistrationNumber { get; set; }
    public string? Specialty { get; set; }
}

public sealed class MedicalRecord : BaseAuditableEntity
{
    public required int PatientId { get; init; }
    public required string RecordNumber { get; init; }
    public required DateTimeOffset OpenedAt { get; init; }
    public DateTimeOffset? ClosedAt { get; set; }
}

public enum PatientConditionStatus
{
    Suspected = 1,
    Confirmed = 2,
    Resolved = 3,
    RuledOut = 4
}

public sealed class PatientCondition : BaseAuditableEntity
{
    public required int MedicalRecordId { get; init; }
    public int? CareEncounterId { get; init; }
    public int? ConditionDefinitionId { get; set; }
    public required int RecordedByClinicianId { get; init; }
    // Keep the clinical wording even when a reference term is also selected.
    public required string ClinicalName { get; set; }
    public required PatientConditionStatus Status { get; set; }
    public DateOnly? OnsetOn { get; set; }
    public DateOnly? ResolvedOn { get; set; }
    public string? Notes { get; set; }
}

public enum ClinicalInformationVerification
{
    Unverified = 1,
    Confirmed = 2,
    EnteredInError = 3
}

public sealed class PatientAllergy : BaseAuditableEntity
{
    public required int MedicalRecordId { get; init; }
    public required int RecordedByClinicianId { get; init; }
    public int? MedicationId { get; set; }
    public required string SubstanceName { get; set; }
    public string? ReactionDescription { get; set; }
    public ClinicalInformationVerification Verification { get; set; } = ClinicalInformationVerification.Unverified;
}
