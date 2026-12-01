using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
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
    public sealed record LoginBody(
        [property: JsonPropertyName("mobile")] [Required, StringLength(32)] string Mobile,
        [property: JsonPropertyName("password")] [Required, StringLength(128)] string Password);

    public sealed record LoginResponse(
        [property: JsonPropertyName("accessToken")] string AccessToken,
        [property: JsonPropertyName("tokenType")] string TokenType,
        [property: JsonPropertyName("expiresIn")] int ExpiresIn);

    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(LocalClinicIdentity.LoginLimit)]
    [RequestSizeLimit(4096)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<LoginResponse>> Login(LoginBody body, [FromServices] UserManager<IdentityUser> users,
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
        return Ok(new LoginResponse(jwt.Issue(user.Id, roles), "Bearer", jwt.ExpiresIn));
    }
}
