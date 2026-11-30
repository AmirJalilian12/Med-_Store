using System.Threading.RateLimiting;
using Infrastructure.Persistence.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;

namespace Web.Common;

internal static class LocalClinicIdentity
{
    public const string LoginLimit = "clinic-login";
    public const string AdminRole = "clinic_admin";

    public static void AddLocalClinicIdentity(this IServiceCollection services)
    {
        services.AddIdentityCore<IdentityUser>(options =>
        {
            options.Password.RequiredLength = 12;
            options.Lockout.AllowedForNewUsers = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
        }).AddRoles<IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>().AddSignInManager();
        services.AddSingleton<UnknownPasswordCheck>();
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddFixedWindowLimiter(LoginLimit, limit =>
            {
                limit.PermitLimit = 30;
                limit.Window = TimeSpan.FromMinutes(1);
                limit.QueueLimit = 0;
            });
        });
    }

    public static async Task<int> CreateAdminAsync(WebApplication app)
    {
        if (app.Services.GetService<LocalClinicalJwt>() is null || Console.IsInputRedirected)
        {
            Console.Error.WriteLine("Enable local JWT and run this command in an interactive terminal.");
            return 1;
        }
        Console.Write("Admin mobile: ");
        var mobile = ClinicMobile.Normalize(Console.ReadLine());
        if (mobile is null) { Console.Error.WriteLine("Invalid Iranian mobile number."); return 1; }
        await using var scope = app.Services.CreateAsyncScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await using var transaction = await db.Database.BeginTransactionAsync();
        if (await users.FindByNameAsync(mobile) is not null)
        {
            Console.Error.WriteLine("This account already exists. No role was changed.");
            return 1;
        }
        var password = ReadPassword("Password (12+ characters, uppercase, lowercase, digit and symbol): ");
        if (password != ReadPassword("Repeat password: "))
        {
            Console.Error.WriteLine("Passwords do not match.");
            return 1;
        }
        if (!await roles.RoleExistsAsync(AdminRole) && !Report(await roles.CreateAsync(new IdentityRole(AdminRole)))) return 1;
        var user = new IdentityUser { UserName = mobile, PhoneNumber = mobile };
        if (!Report(await users.CreateAsync(user, password)) || !Report(await users.AddToRoleAsync(user, AdminRole))) return 1;
        await transaction.CommitAsync();
        Console.WriteLine("Clinic administrator created.");
        return 0;
    }

    private static bool Report(IdentityResult result)
    {
        foreach (var error in result.Errors) Console.Error.WriteLine(error.Description);
        return result.Succeeded;
    }

    private static string ReadPassword(string prompt)
    {
        Console.Write(prompt);
        var value = new System.Text.StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter) break;
            if (key.Key == ConsoleKey.Backspace && value.Length > 0) value.Length--;
            else if (!char.IsControl(key.KeyChar) && value.Length < 128) value.Append(key.KeyChar);
        }
        Console.WriteLine();
        return value.ToString();
    }
}

internal sealed class UnknownPasswordCheck
{
    private readonly IdentityUser user = new();
    private readonly PasswordHasher<IdentityUser> hasher = new();
    private readonly string hash;
    public UnknownPasswordCheck() => hash = hasher.HashPassword(user, Guid.NewGuid().ToString());
    public void Verify(string password) => hasher.VerifyHashedPassword(user, hash, password);
}
