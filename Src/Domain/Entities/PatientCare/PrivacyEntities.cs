using Domain.Entities.BaseEntities;

namespace Domain.Entities.PatientCare;

public enum ClinicalAttachmentKind
{
    Image = 1,
    Video = 2,
    Document = 3
}

public sealed class ClinicalAttachment : BaseAuditableEntity
{
    public required int MedicalRecordId { get; init; }
    public int? CareEncounterId { get; init; }
    public int? SurgicalCaseId { get; init; }
    public int? PatientCareInstructionId { get; init; }
    public required ClinicalAttachmentKind Kind { get; init; }
    // Identifies an object in private storage; never a public URL or a wwwroot path.
    public required string StorageKey { get; init; }
    public required string ContentType { get; init; }
    public required long SizeInBytes { get; init; }
    public string? DisplayName { get; set; }
}

public enum PatientConsentPurpose
{
    ClinicalPhotography = 1,
    EducationalUseOfImages = 2
}

public sealed class PatientConsent : BaseAuditableEntity
{
    public required int MedicalRecordId { get; init; }
    public required PatientConsentPurpose Purpose { get; init; }
    public int? ClinicalAttachmentId { get; init; }
    public required string ConsentTextVersion { get; init; }
    public required DateTimeOffset GrantedAt { get; init; }
    public DateTimeOffset? RevokedAt { get; set; }
}

public enum RecordAccessAction
{
    View = 1,
    Download = 2,
    Create = 3,
    Update = 4,
    Export = 5,
    LinkAccount = 6,
    Share = 7,
    StopSharing = 8,
    IssueAccountInvitation = 9
}

// Store as append-only in persistence; never include clinical text in audit events.
public sealed class MedicalRecordAccessEvent
{
    public long Id { get; init; }
    public required int MedicalRecordId { get; init; }
    public required string ActorAccountId { get; init; }
    public required RecordAccessAction Action { get; init; }
    public required DateTimeOffset OccurredAt { get; init; }
    public bool AccessGranted { get; init; }
}
