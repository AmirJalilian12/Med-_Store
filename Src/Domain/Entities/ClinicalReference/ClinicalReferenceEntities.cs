using Domain.Entities.BaseEntities;

namespace Domain.Entities.ClinicalReference;

// These are reference definitions, not diagnoses or operations performed on patients.
public sealed class ConditionDefinition : BaseAuditableEntity
{
    public required string Name { get; set; }
    public string? TerminologySystem { get; set; }
    public string? TerminologyCode { get; set; }
}

public sealed class ProcedureDefinition : BaseAuditableEntity
{
    public required string Name { get; set; }
    public string? TerminologySystem { get; set; }
    public string? TerminologyCode { get; set; }
}

public sealed class Medication : BaseAuditableEntity
{
    public required string GenericName { get; set; }
    public string? BrandName { get; set; }
    public string? DosageForm { get; set; }
    public string? Strength { get; set; }
}
