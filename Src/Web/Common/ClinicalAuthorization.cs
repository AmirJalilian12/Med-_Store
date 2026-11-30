using Domain.Entities.PatientCare;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace Web.Common;

internal static class ClinicalAuthorization
{
    public const string PatientPortal = "PatientPortal";
    public const string Scheduling = "ClinicScheduling";
    public const string AccountLinking = "ClinicAccountLinking";
    public const string ClinicAdministration = "ClinicAdministration";
    public const string ClinicalCare = "ClinicalCare";

    public static void AddClinicalAuthorization(this WebApplicationBuilder builder)
    {
        var authority = builder.Configuration["ClinicalAuth:Authority"]?.Trim();
        var audience = builder.Configuration["ClinicalAuth:Audience"]?.Trim();
        var disabled = string.IsNullOrEmpty(authority) && string.IsNullOrEmpty(audience);
        if (!disabled && (string.IsNullOrEmpty(audience) || !Uri.TryCreate(authority, UriKind.Absolute, out var uri)
            || uri.Scheme != Uri.UriSchemeHttps || uri.UserInfo.Length > 0 || uri.Query.Length > 0 || uri.Fragment.Length > 0))
            throw new InvalidOperationException("ClinicalAuth needs an HTTPS Authority and an Audience.");

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
        {
            options.Authority = authority;
            options.Audience = audience;
            options.MapInboundClaims = false;
            options.RequireHttpsMetadata = true;
            options.IncludeErrorDetails = false;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateIssuerSigningKey = true,
                ValidateLifetime = true,
                RequireSignedTokens = true,
                RequireExpirationTime = true,
                ClockSkew = TimeSpan.FromMinutes(1),
                NameClaimType = "sub",
                RoleClaimType = "role"
            };
            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    if (disabled) context.NoResult();
                    return Task.CompletedTask;
                },
                OnTokenValidated = context =>
                {
                    var subjects = context.Principal?.FindAll("sub").ToArray();
                    if (subjects is not { Length: 1 } || !ClinicalAccountId.IsValid(subjects[0].Value))
                        context.Fail("A valid token subject is required.");
                    return Task.CompletedTask;
                }
            };
        });

        builder.Services.AddAuthorizationBuilder()
            .AddPolicy(PatientPortal, p => p.RequireAuthenticatedUser().RequireClaim("sub"))
            .AddPolicy(Scheduling, p => p.RequireAuthenticatedUser().RequireRole("clinic_scheduler", "clinic_admin"))
            .AddPolicy(AccountLinking, p => p.RequireAuthenticatedUser().RequireRole("clinic_account_linker"))
            .AddPolicy(ClinicAdministration, p => p.RequireAuthenticatedUser().RequireRole("clinic_admin"))
            .AddPolicy(ClinicalCare, p => p.RequireAuthenticatedUser().RequireRole("clinic_clinician"));
    }
}
