namespace Domain.Entities.PatientCare;

public static class ClinicalAccountId
{
    // An opaque, case-sensitive OIDC subject, not a phone number or account display name.
    public static bool IsValid(string? value) => value is { Length: > 0 and <= 255 }
        && value.All(character => character is >= '!' and <= '~');
}
