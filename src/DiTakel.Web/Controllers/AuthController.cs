using DiTakel.Contracts.V1.Auth;
using DiTakel.Web.Clients;
using DiTakel.Web.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DiTakel.Web.Controllers;

[Route("auth")]
public sealed class AuthController(SessionTicketVault vault, DiTakelApiClient api, IConfiguration configuration) : Controller
{
    [HttpGet("login")]
    public IActionResult Login()
    {
        ViewData["SimulationEnabled"] = configuration.GetValue<bool>("Simulation:Enabled");
        if (!configuration.GetValue<bool>("Simulation:Enabled")) return View("Login", new LoginViewModel { Message = "Login simulasi nonaktif pada environment ini." });
        if (!Request.Cookies.TryGetValue(WebSessionMiddleware.CookieName, out var reference) || vault.Get(reference) is null)
        {
            reference = vault.CreatePreAuth(WebSessionMiddleware.NewBinding());
            Response.Cookies.Append(WebSessionMiddleware.CookieName, reference, WebSessionMiddleware.CookieOptions());
        }
        Response.Headers.CacheControl = "no-store";
        ViewData["SimulationEnabled"] = true;
        return View("Login", new LoginViewModel());
    }

    [EnableRateLimiting("OtpRequestOuter"), HttpPost("otp/request")]
    public async Task<IActionResult> RequestOtp(LoginViewModel model, CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "no-store";
        ViewData["SimulationEnabled"] = true;
        if (!configuration.GetValue<bool>("Simulation:Enabled")) return NotFound();
        var ticket = CurrentTicket();
        if (ticket is null) return RedirectToAction(nameof(Login));
        try
        {
            var result = await api.RequestOtpAsync(new OtpRequest(model.Phone ?? "", ticket.BindingToken), cancellationToken);
            if (result is null) { model.Message = "Permintaan OTP tidak dapat diproses."; return View("Login", model); }
            model.ChallengeId = result.ChallengeId; model.SimulationOtp = result.SimulationOtp;
            model.Message = $"Kode simulasi berlaku {result.ExpiresInSeconds} detik. Kode hanya ditampilkan pada browser ini.";
        }
        catch (HttpRequestException) { model.Message = "Layanan autentikasi tidak tersedia."; }
        catch (TaskCanceledException) { model.Message = "Layanan autentikasi tidak merespons."; }
        return View("Login", model);
    }

    [EnableRateLimiting("OtpVerifyOuter"), HttpPost("otp/verify")]
    public async Task<IActionResult> Verify(LoginViewModel model, CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "no-store";
        ViewData["SimulationEnabled"] = true;
        if (!configuration.GetValue<bool>("Simulation:Enabled")) return NotFound();
        var reference = Request.Cookies[WebSessionMiddleware.CookieName];
        var ticket = CurrentTicket();
        if (ticket is null || model.ChallengeId is null) return RedirectToAction(nameof(Login));
        AuthSession? session;
        try { session = await api.VerifyOtpAsync(new OtpVerify(model.ChallengeId.Value, model.Code ?? "", ticket.BindingToken), cancellationToken); }
        catch (HttpRequestException) { session = null; model.Message = "Layanan autentikasi tidak tersedia."; }
        catch (TaskCanceledException) { session = null; model.Message = "Layanan autentikasi tidak merespons."; }
        if (session is null)
        {
            model.SimulationOtp = null;
            model.Message ??= "Kode tidak valid atau kedaluwarsa. Minta kode baru.";
            return View("Login", model);
        }
        var freshReference = vault.RotateToAuthenticated(reference!, session);
        if (freshReference is null) { await api.LogoutAsync(session.AccessToken, cancellationToken); return StatusCode(503); }
        Response.Cookies.Append(WebSessionMiddleware.CookieName, freshReference, WebSessionMiddleware.CookieOptions());
        return RedirectToAction("Index", "Home");
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "no-store";
        var reference = Request.Cookies[WebSessionMiddleware.CookieName];
        var ticket = CurrentTicket();
        var confirmed = ticket?.AccessToken is { } token && await TryLogoutAsync(token, cancellationToken);
        if (reference is not null) vault.Remove(reference);
        Response.Cookies.Delete(WebSessionMiddleware.CookieName, WebSessionMiddleware.CookieOptions());
        return View("LoggedOut", confirmed);
    }

    private SessionTicketVault.Ticket? CurrentTicket() => Request.Cookies.TryGetValue(WebSessionMiddleware.CookieName, out var reference) ? vault.Get(reference) : null;
    private async Task<bool> TryLogoutAsync(string token, CancellationToken ct)
    {
        try { return await api.LogoutAsync(token, ct); }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException) { return false; }
    }
}

public sealed class LoginViewModel
{
    public string? Phone { get; set; }
    public Guid? ChallengeId { get; set; }
    public string? Code { get; set; }
    public string? SimulationOtp { get; set; }
    public string? Message { get; set; }
}
