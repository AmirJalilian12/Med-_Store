using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using Infrastructure.Persistence.Context;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using System.Text.Json;
using Xunit;

public sealed class ClinicLoginTests
{
    [Fact]
    public async Task MobileLoginIssuesJwtAndPoliciesEnforceIdentityAndRole()
    {
        using var app = new App();
        using var client = app.CreateClient();
        const string password = "Example-only-94!";
        string adminId;
        await using (var scope = app.Services.CreateAsyncScope())
        {
            var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var admin = new IdentityUser { UserName = "+989120000001" };
            Assert.True((await users.CreateAsync(admin, password)).Succeeded);
            Assert.NotNull(admin.PasswordHash);
            Assert.NotEqual(password, admin.PasswordHash);
            Assert.True((await roles.CreateAsync(new IdentityRole("clinic_admin"))).Succeeded);
            Assert.True((await users.AddToRoleAsync(admin, "clinic_admin")).Succeeded);
            Assert.True((await users.CreateAsync(new IdentityUser { UserName = "+989120000002" }, password)).Succeeded);
            adminId = admin.Id;
        }

        var route = "/api/Clinic/reference/conditions";
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync(route, new { name = "Test" })).StatusCode);
        using var invalidBody = await client.PostAsJsonAsync("/api/auth/login", new { mobile = "09120000001" });
        Assert.Equal(HttpStatusCode.BadRequest, invalidBody.StatusCode);
        using var invalid = await Login(client, "09120000001", "wrong");
        Assert.Equal(HttpStatusCode.Unauthorized, invalid.StatusCode);
        using var login = await Login(client, "۰۹۱۲۰۰۰۰۰۰۱", password);
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        Assert.True(login.Headers.CacheControl?.NoStore);
        Assert.False(login.Headers.Contains("Set-Cookie"));
        using var json = JsonDocument.Parse(await login.Content.ReadAsStringAsync());
        Assert.Equal(new[] { "accessToken", "expiresIn", "tokenType" },
            json.RootElement.EnumerateObject().Select(p => p.Name).OrderBy(name => name, StringComparer.Ordinal));
        var adminToken = Assert.IsType<Token>(await login.Content.ReadFromJsonAsync<Token>());
        Assert.Equal(900, adminToken.ExpiresIn);
        Assert.Equal("Bearer", adminToken.TokenType);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(adminToken.AccessToken);
        Assert.Equal(TimeSpan.FromSeconds(adminToken.ExpiresIn), jwt.ValidTo - jwt.ValidFrom);
        var bearer = app.Services.GetRequiredService<IOptionsMonitor<JwtBearerOptions>>().Get(JwtBearerDefaults.AuthenticationScheme);
        Assert.True(bearer.TokenValidationParameters.ValidateLifetime);
        Assert.Equal(TimeSpan.Zero, bearer.TokenValidationParameters.ClockSkew);
        Assert.Equal(adminId, jwt.Subject);
        Assert.Contains(jwt.Claims, c => c.Type == "role" && c.Value == "clinic_admin");
        Assert.DoesNotContain(jwt.Claims, c => c.Value.Contains("989120000001"));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken.AccessToken + "A");
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync(route, new { name = "Test" })).StatusCode);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken.AccessToken);
        Assert.Equal(HttpStatusCode.Created, (await client.PostAsJsonAsync(route, new { name = "Test" })).StatusCode);
        client.DefaultRequestHeaders.Authorization = null;
        using var ordinaryLogin = await Login(client, "+989120000002", password);
        var ordinary = Assert.IsType<Token>(await ordinaryLogin.Content.ReadFromJsonAsync<Token>());
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", ordinary.AccessToken);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsJsonAsync(route, new { name = "Test" })).StatusCode);
        client.DefaultRequestHeaders.Authorization = null;
        for (int i = 0; i < 5; i++)
            Assert.Equal(HttpStatusCode.Unauthorized, (await Login(client, "09120000002", "wrong")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await Login(client, "09120000002", password)).StatusCode);
    }

    private static Task<HttpResponseMessage> Login(HttpClient client, string mobile, string password) =>
        client.PostAsJsonAsync("/api/auth/login", new { mobile, password });

    private sealed record Token(string AccessToken, string TokenType, int ExpiresIn);

    private sealed class App : WebApplicationFactory<Program>
    {
        private readonly string database = Guid.NewGuid().ToString();
        private readonly string key = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseSetting("Database:InitializeOnStartup", "false");
            builder.UseSetting("ClinicalAuth:LocalEnabled", "true");
            builder.UseSetting("ClinicalAuth:SigningKey", key);
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
                services.RemoveAll<Microsoft.EntityFrameworkCore.Infrastructure.IDbContextOptionsConfiguration<ApplicationDbContext>>();
                services.AddDbContext<ApplicationDbContext>(options => options.UseInMemoryDatabase(database));
            });
        }
    }
}
