using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Web.Common;

namespace Web.Controllers;

[ApiController]
[Route("api/auth")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AuthController : ControllerBase
{
    public sealed record LoginBody([Required, StringLength(32)] string Mobile, [Required, StringLength(128)] string Password);

    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(LocalClinicIdentity.LoginLimit)]
    [RequestSizeLimit(4096)]
    public async Task<IActionResult> Login(LoginBody body, [FromServices] UserManager<IdentityUser> users,
        [FromServices] SignInManager<IdentityUser> signIn)
    {
        var services = HttpContext.RequestServices;
        if (services.GetService<LocalClinicalJwt>() is not { } jwt) return NotFound();
        var mobile = ClinicMobile.Normalize(body.Mobile);
        var user = mobile is null ? null : await users.FindByNameAsync(mobile);
        if (user is null)
        {
            services.GetRequiredService<UnknownPasswordCheck>().Verify(body.Password);
            return Unauthorized();
        }
        if (!(await signIn.CheckPasswordSignInAsync(user, body.Password, lockoutOnFailure: true)).Succeeded)
            return Unauthorized();

        var roles = await users.GetRolesAsync(user);
        return Ok(new { accessToken = jwt.Issue(user.Id, roles), tokenType = "Bearer", expiresIn = jwt.ExpiresIn });
    }
}
