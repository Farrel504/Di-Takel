using DiTakel.Contracts.V1.Auth;
using DiTakel.Contracts.V1.Common;
using DiTakel.Web.Areas.Warehouse.Clients;
using DiTakel.Web.Areas.Warehouse.Models;
using DiTakel.Web.Security;
using Microsoft.AspNetCore.Mvc;

namespace DiTakel.Web.Areas.Warehouse.Controllers;

/// <summary>
/// Antrean Fulfillment, Status Pengiriman and order detail for WAREHOUSE (T08).
/// The Web checks the role for navigation; the API repeats every role, scope, state and version check.
/// Antiforgery is enforced globally on every POST (AutoValidateAntiforgeryToken in Program.cs).
/// </summary>
[Area("Warehouse")]
[Route("warehouse")]
public sealed class WarehouseController(IHttpClientFactory httpClientFactory) : Controller
{
    private WarehouseApi Api => new(httpClientFactory.CreateClient(WarehouseApi.ClientName));

    [HttpGet("")]
    public IActionResult Index() => SeeOther("/warehouse/dashboard");

    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard(CancellationToken ct)
    {
        if (Gate() is { } denied) return denied;
        var dashboard = await Api.DashboardAsync(Bearer(), ct);
        if (!dashboard.Ok) return ErrorView(dashboard.Status);
        var queue = await Api.QueueAsync(Bearer(), null, 1, ct);
        if (!queue.Ok) return ErrorView(queue.Status);
        var next = queue.Value! with { Items = queue.Value!.Items.Take(5).ToList() };
        return View(new DashboardViewModel(dashboard.Value!, next));
    }

    [HttpGet("queue")]
    public async Task<IActionResult> Queue(string? q, int page = 1, CancellationToken ct = default)
    {
        if (Gate() is { } denied) return denied;
        var result = await Api.QueueAsync(Bearer(), Clean(q), Math.Clamp(page, 1, 10000), ct);
        return result.Ok ? View(new QueueViewModel(result.Value!, Clean(q))) : ErrorView(result.Status);
    }

    [HttpGet("shipments")]
    public async Task<IActionResult> Shipments(string? q, string? status, int page = 1, CancellationToken ct = default)
    {
        if (Gate() is { } denied) return denied;
        var filter = status is "SHIPPED" or "DELIVERED" ? status : null;
        var result = await Api.ShipmentsAsync(Bearer(), Clean(q), filter, Math.Clamp(page, 1, 10000), ct);
        return result.Ok ? View(new ShipmentsViewModel(result.Value!, Clean(q), filter)) : ErrorView(result.Status);
    }

    [HttpGet("orders/{id:long}")]
    public async Task<IActionResult> Detail(long id, string? done, CancellationToken ct)
    {
        if (Gate() is { } denied) return denied;
        var result = await Api.DetailAsync(Bearer(), id, ct);
        return result.Ok ? View(new OrderDetailViewModel(result.Value!, WarehouseDisplay.DoneMessage(done), null)) : ErrorView(result.Status);
    }

    [HttpPost("orders/{id:long}/pack")]
    public async Task<IActionResult> Pack(long id, [FromForm] CommandForm form, CancellationToken ct)
    {
        if (Gate() is { } denied) return denied;
        if (form is null) return ErrorView(StatusCodes.Status400BadRequest);
        var result = await Api.PackAsync(Bearer(), id, new Command(form.RowVersion ?? ""), ct);
        return await AfterCommandAsync(id, result, "packed", null, ct);
    }

    [HttpPost("orders/{id:long}/ship")]
    public async Task<IActionResult> Ship(long id, [FromForm] ShipForm form, CancellationToken ct)
    {
        if (Gate() is { } denied) return denied;
        if (form is null) return ErrorView(StatusCodes.Status400BadRequest);
        var tracking = WarehouseDisplay.NormalizeTracking(form.TrackingNo);
        if (!WarehouseDisplay.IsValidTracking(tracking))
            return await ReshowAsync(id, null, tracking, "Format nomor resi: SIM- diikuti 6–20 huruf kapital atau angka, misalnya SIM-DEMO001.", ct);
        var result = await Api.ShipAsync(Bearer(), id, new Ship(form.RowVersion ?? "", tracking), ct);
        return await AfterCommandAsync(id, result, "shipped", tracking, ct);
    }

    [HttpPost("orders/{id:long}/deliver")]
    public async Task<IActionResult> Deliver(long id, [FromForm] CommandForm form, CancellationToken ct)
    {
        if (Gate() is { } denied) return denied;
        if (form is null) return ErrorView(StatusCodes.Status400BadRequest);
        var result = await Api.DeliverAsync(Bearer(), id, new Command(form.RowVersion ?? ""), ct);
        return await AfterCommandAsync(id, result, "delivered", null, ct);
    }

    private async Task<IActionResult> AfterCommandAsync(long id, ApiResult<OrderDetail> result, string done, string? tracking, CancellationToken ct)
    {
        if (result.Ok) return SeeOther($"/warehouse/orders/{id}?done={done}");
        return (result.Status, result.Code) switch
        {
            (409, "STALE_VERSION") => await ReshowAsync(id, "Pesanan ini baru saja diubah oleh petugas lain. Data di bawah sudah dimuat ulang; periksa lalu ulangi bila masih perlu.", null, null, ct),
            (409, "INVALID_TRANSITION") => await ReshowAsync(id, "Status pesanan sudah berubah sehingga aksi ini tidak berlaku lagi. Data sudah dimuat ulang.", null, null, ct),
            (409, "DUPLICATE_TRACKING") => await ReshowAsync(id, null, tracking, "Nomor resi sudah digunakan pesanan lain. Gunakan nomor lain.", ct),
            (400, _) when tracking is not null => await ReshowAsync(id, null, tracking, "Nomor resi tidak valid.", ct),
            (400, _) => await ReshowAsync(id, "Permintaan tidak valid. Muat ulang halaman lalu coba lagi.", null, null, ct),
            _ => ErrorView(result.Status)
        };
    }

    /// <summary>Re-reads the order from the API (server truth) and shows it with the message. Never re-uses stale client data.</summary>
    private async Task<IActionResult> ReshowAsync(long id, string? error, string? tracking, string? trackingError, CancellationToken ct)
    {
        var fresh = await Api.DetailAsync(Bearer(), id, ct);
        if (!fresh.Ok) return ErrorView(fresh.Status);
        Response.StatusCode = trackingError is not null ? StatusCodes.Status400BadRequest : StatusCodes.Status409Conflict;
        return View("Detail", new OrderDetailViewModel(fresh.Value!, null, error, tracking, trackingError));
    }

    private IActionResult? Gate()
    {
        if (HttpContext.Items["DiTakel.Actor"] is not Actor actor || HttpContext.Items["DiTakel.Ticket"] is not SessionTicketVault.Ticket { AccessToken: not null })
            return Redirect("/auth/login");
        return actor.Role == "WAREHOUSE" ? null : ErrorView(StatusCodes.Status403Forbidden);
    }

    private string Bearer() => ((SessionTicketVault.Ticket)HttpContext.Items["DiTakel.Ticket"]!).AccessToken!;

    private static string? Clean(string? q)
    {
        var term = q?.Trim();
        return string.IsNullOrEmpty(term) ? null : term.Length > 100 ? term[..100] : term;
    }

    private StatusCodeResult SeeOther(string localUrl)
    {
        Response.Headers.Location = localUrl;
        return StatusCode(StatusCodes.Status303SeeOther);
    }

    /// <summary>API unreachable or timed out: fail closed with a generic page, no exception detail (SEC-15).</summary>
    public override void OnActionExecuted(Microsoft.AspNetCore.Mvc.Filters.ActionExecutedContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (context.Exception is HttpRequestException or TaskCanceledException && !HttpContext.RequestAborted.IsCancellationRequested)
        {
            context.Result = ErrorView(StatusCodes.Status503ServiceUnavailable);
            context.ExceptionHandled = true;
        }
    }

    private ViewResult ErrorView(int status)
    {
        var model = status switch
        {
            400 => new WarehouseErrorViewModel(400, "Permintaan tidak valid", "Muat ulang halaman lalu coba lagi."),
            401 => new WarehouseErrorViewModel(401, "Sesi berakhir", "Silakan masuk kembali."),
            403 => new WarehouseErrorViewModel(403, "Akses ditolak", "Halaman ini hanya untuk Petugas Gudang."),
            404 => new WarehouseErrorViewModel(404, "Pesanan tidak ditemukan", "Pesanan tidak ada atau belum diserahkan ke gudang."),
            429 => new WarehouseErrorViewModel(429, "Terlalu banyak permintaan", "Tunggu sebentar lalu coba lagi."),
            _ => new WarehouseErrorViewModel(503, "Layanan belum tersedia", "Server sedang tidak dapat dihubungi. Coba lagi nanti.")
        };
        Response.StatusCode = model.Status;
        return View("Problem", model);
    }
}
