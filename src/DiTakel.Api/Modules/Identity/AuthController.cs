using DiTakel.Application.Modules.Identity;
using DiTakel.Contracts.V1.Auth;
using DiTakel.Contracts.V1.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DiTakel.Api.Modules.Identity;

[ApiController]
[Route("api/v1/auth")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AuthController(ISimulationAuth auth, IConfiguration configuration) : ControllerBase
{
    [AllowAnonymous, EnableRateLimiting("OtpRequestOuter"), HttpPost("otp/request")]
    public async Task<IActionResult> RequestOtp([FromBody] OtpRequest request, CancellationToken cancellationToken)
    {
        if (!configuration.GetValue<bool>("Simulation:Enabled")) return NotFound(new Problem("about:blank", "Tidak ditemukan", 404, "NOT_FOUND", HttpContext.TraceIdentifier));
        var remote = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return Ok(await auth.RequestAsync(request, remote, cancellationToken));
    }

    [AllowAnonymous, EnableRateLimiting("OtpVerifyOuter"), HttpPost("otp/verify")]
    public async Task<IActionResult> VerifyOtp([FromBody] OtpVerify request, CancellationToken cancellationToken)
    {
        if (!configuration.GetValue<bool>("Simulation:Enabled")) return NotFound(new Problem("about:blank", "Tidak ditemukan", 404, "NOT_FOUND", HttpContext.TraceIdentifier));
        var remote = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var session = await auth.VerifyAsync(request, remote, cancellationToken);
        return session is null ? BadRequest(new Problem("about:blank", "Kode tidak valid atau kedaluwarsa", 400, "INVALID_OTP", HttpContext.TraceIdentifier)) : Ok(session);
    }

    [Authorize, HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        var token = ReadBearer();
        var actor = token is null ? null : await auth.GetActorAsync(token, cancellationToken);
        return actor is null ? Unauthorized() : Ok(actor);
    }

    [Authorize, HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        var token = ReadBearer();
        if (token is null) return Unauthorized();
        await auth.RevokeAsync(token, cancellationToken);
        return NoContent();
    }

    private string? ReadBearer()
    {
        var value = Request.Headers.Authorization.ToString();
        return value.StartsWith("Bearer ", StringComparison.Ordinal) ? value[7..] : null;
    }
}
