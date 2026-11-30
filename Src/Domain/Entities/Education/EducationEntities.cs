using Domain.Entities.BaseEntities;

namespace Domain.Entities.Education;

public enum EducationKind
{
    General = 1,
    ConditionGuide = 2,
    ProcedureOverview = 3,
    BeforeSurgery = 4,
    AfterSurgery = 5,
    MedicationGuide = 6
}

public enum EducationReviewStatus
{
    Draft = 1,
    InReview = 2,
    Approved = 3,
    ChangesRequested = 4
}

public enum EducationalMediaKind
{
    Image = 1,
    Video = 2
}

public sealed class EducationTopic : BaseAuditableEntity
{
    public required string Title { get; set; }
    public required string Slug { get; set; }
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
}

public sealed class EducationalArticle : BaseAuditableEntity
{
    public required int TopicId { get; init; }
    public required string Slug { get; init; }
    public string LanguageCode { get; init; } = "fa";
    public required EducationKind Kind { get; init; }
    public int? ConditionDefinitionId { get; init; }
    public int? ProcedureDefinitionId { get; init; }
    public int? MedicationId { get; init; }
    // The public API must read only this revision, never the latest draft.
    public int? PublishedRevisionId { get; set; }
    public DateTimeOffset? ArchivedAt { get; set; }
    public ICollection<EducationalArticleRevision> Revisions { get; } = new List<EducationalArticleRevision>();
}

public sealed class EducationalArticleRevision : BaseAuditableEntity
{
    public required int ArticleId { get; init; }
    public required int VersionNumber { get; init; }
    public required string Title { get; set; }
    public required string Summary { get; set; }
    public EducationReviewStatus ReviewStatus { get; set; } = EducationReviewStatus.Draft;
    public int? ReviewedByClinicianId { get; set; }
    public DateTimeOffset? ReviewedAt { get; set; }
    public DateTimeOffset? PublishedAt { get; set; }
    public DateTimeOffset? NextReviewDueAt { get; set; }
    public string? ReviewComment { get; set; }
    public ICollection<EducationalContentBlock> Blocks { get; } = new List<EducationalContentBlock>();
    public ICollection<EducationalSource> Sources { get; } = new List<EducationalSource>();
}

public sealed class EducationalContentBlock : BaseAuditableEntity
{
    public required int ArticleRevisionId { get; init; }
    public required int DisplayOrder { get; set; }
    public string? Heading { get; set; }
    public string? Text { get; set; }
    public int? EducationalMediaId { get; set; }
    public string? Caption { get; set; }
    public string? AltText { get; set; }
    public string? VideoTranscript { get; set; }
}

public sealed class EducationalMedia : BaseAuditableEntity
{
    public required EducationalMediaKind Kind { get; init; }
    public required string StorageKey { get; init; }
    public required string ContentType { get; init; }
    public required long SizeInBytes { get; init; }
    public TimeSpan? Duration { get; init; }
}

public sealed class EducationalSource : BaseAuditableEntity
{
    public required int ArticleRevisionId { get; init; }
    public required string Title { get; set; }
    public string? Publisher { get; set; }
    public string? Url { get; set; }
    public DateOnly? PublishedOn { get; set; }
    public DateOnly? AccessedOn { get; set; }
}
