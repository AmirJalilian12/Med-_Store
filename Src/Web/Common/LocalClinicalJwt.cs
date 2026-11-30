using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;

namespace Web.Common;

internal sealed class LocalClinicalJwt
{
    private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(15);
    public const string Issuer = "medstore-local";
    public const string Audience = "medstore-clinical-api";
    public SymmetricSecurityKey Key { get; }

    public LocalClinicalJwt(string? encodedKey)
    {
        byte[] key;
        try { key = Convert.FromBase64String(encodedKey ?? ""); }
        catch (FormatException) { throw new InvalidOperationException("Set ClinicalAuth:SigningKey to a random base64 key (at least 32 bytes)."); }
        if (key.Length < 32)
            throw new InvalidOperationException("Set ClinicalAuth:SigningKey to a random base64 key (at least 32 bytes).");
        Key = new SymmetricSecurityKey(key);
    }

    public string Issue(string subject, IEnumerable<string> roles)
    {
        var claims = new List<Claim> { new("sub", subject), new("jti", Guid.NewGuid().ToString("N")) };
        claims.AddRange(roles.Select(role => new Claim("role", role)));
        var now = DateTime.UtcNow;
        return new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
            Issuer, Audience, claims, now, now.Add(Lifetime), new SigningCredentials(Key, SecurityAlgorithms.HmacSha256)));
    }

    public int ExpiresIn => (int)Lifetime.TotalSeconds;
}
