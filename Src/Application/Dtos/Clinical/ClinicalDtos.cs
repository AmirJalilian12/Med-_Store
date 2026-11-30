using Domain.Entities.Education;
using Domain.Entities.PatientCare;

namespace Application.Dtos.Clinical;

public sealed record EducationTopicDto(int Id, string Slug, string Title, string? Description);
public sealed record IntakeDto(int PatientId, int MedicalRecordId);
public sealed record PatientAccountInvitationDto(string Code, DateTimeOffset ExpiresAt);
public sealed record ClinicalCreatedDto(int Id);
public sealed record EducationArticleDto(int Id, string Slug, string LanguageCode, EducationKind Kind,
    string Title, string Summary, DateTimeOffset PublishedAt);
public sealed record EducationBlockDto(int DisplayOrder, string? Heading, string? Text, int? MediaId,
    string? Caption, string? AltText, string? VideoTranscript);
public sealed record EducationSourceDto(string Title, string? Publisher, string? Url, DateOnly? PublishedOn);
public sealed record EducationDetailDto(EducationArticleDto Article, IReadOnlyList<EducationBlockDto> Blocks,
    IReadOnlyList<EducationSourceDto> Sources);
public sealed record AppointmentDto(int Id, int ClinicianId, string ClinicianName, VisitMode Mode,
    DateTimeOffset StartsAt, DateTimeOffset EndsAt, AppointmentStatus Status);
public sealed record PrescriptionItemDto(string MedicationName, string? Strength, decimal? DoseAmount,
    string? DoseUnit, string? Route, string? Frequency, DateOnly? StartsOn, DateOnly? EndsOn, string Directions);
public sealed record PortalPrescriptionDto(int Id, DateTimeOffset IssuedAt, IReadOnlyList<PrescriptionItemDto> Items);
public sealed record PortalInstructionDto(int Id, PerioperativeStage Stage, string Title, string Instructions,
    DateTimeOffset IssuedAt, DateTimeOffset? AcknowledgedAt);
public sealed record ScheduledAppointmentDto(int PatientId, AppointmentDto Appointment);
