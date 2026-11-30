using Domain.Entities.BaseEntities;

namespace Domain.Entities.PatientCare;

public enum VisitMode
{
    InPerson = 1,
    Remote = 2
}

public enum AppointmentStatus
{
    Requested = 1,
    Confirmed = 2,
    Completed = 3,
    Cancelled = 4,
    NoShow = 5
}

public enum EncounterStatus
{
    InProgress = 1,
    Completed = 2,
    EnteredInError = 3
}

public sealed class Appointment : BaseAuditableEntity
{
    public required int PatientId { get; init; }
    public required int ClinicianId { get; set; }
    public required VisitMode Mode { get; set; }
    public required DateTimeOffset ScheduledStartsAt { get; set; }
    public required DateTimeOffset ScheduledEndsAt { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Requested;
    public string? CancellationReason { get; set; }
}

public sealed class CareEncounter : BaseAuditableEntity
{
    public required int MedicalRecordId { get; init; }
    public int? AppointmentId { get; init; }
    public required int ClinicianId { get; init; }
    public required VisitMode Mode { get; init; }
    public required DateTimeOffset StartedAt { get; init; }
    public DateTimeOffset? EndedAt { get; set; }
    public EncounterStatus Status { get; set; } = EncounterStatus.InProgress;
}

public sealed class ClinicalNote : BaseAuditableEntity
{
    public required int CareEncounterId { get; init; }
    public required int AuthorClinicianId { get; init; }
    public int? AmendsNoteId { get; init; }
    public string? ChiefComplaint { get; set; }
    public string? History { get; set; }
    public string? Examination { get; set; }
    public string? Assessment { get; set; }
    public string? Plan { get; set; }
    public DateTimeOffset? SignedAt { get; set; }
}
