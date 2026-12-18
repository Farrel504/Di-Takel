using System.Globalization;
using System.Text.RegularExpressions;
using DiTakel.Contracts.V1.Common;

namespace DiTakel.Web.Areas.Warehouse.Models;

public sealed record QueueViewModel(OrderPage Page, string? Q);

public sealed record ShipmentsViewModel(OrderPage Page, string? Q, string? Status);

/// <summary>What the user typed in the ship dialog, shown again with the error (server truth for everything else).</summary>
public sealed record ShipInput(string? TrackingNo, string? Courier, string? FieldError);

/// <summary>What the user typed in the deliver dialog.</summary>
public sealed record DeliverInput(string? RecipientName, string? FieldError);

public sealed record OrderDetailViewModel(OrderDetail Order, string? Message, string? Error, ShipInput? Ship = null, DeliverInput? Deliver = null)
{
    public bool CanPack => Order.Status == "READY_FOR_FULFILLMENT";
    public bool CanShip => Order.Status == "PACKING";
    public bool CanDeliver => Order.Status == "SHIPPED";
}

public sealed record DashboardViewModel(Dashboard Dashboard, OrderPage NextInQueue)
{
    public int Count(string status) => Dashboard.Counts.FirstOrDefault(c => c.Status == status)?.Count ?? 0;
}

public sealed record WarehouseErrorViewModel(int Status, string Title, string Message);

/// <summary>Only the field the Pack and Deliver commands accept. No status, actor or order fields can be posted.</summary>
public sealed class CommandForm
{
    public string? RowVersion { get; set; }
}

/// <summary>Only the fields the Ship command accepts.</summary>
/// <remarks>Ship and delivery times stay server-set (team decision pending on user-entered dates, C4/C5).</remarks>
public sealed class ShipForm
{
    public string? RowVersion { get; set; }
    public string? TrackingNo { get; set; }
    public string? Courier { get; set; }
}

/// <summary>Only the fields the Deliver command accepts.</summary>
public sealed class DeliverForm
{
    public string? RowVersion { get; set; }
    public string? RecipientName { get; set; }
}

public static partial class WarehouseDisplay
{
    private static readonly TimeSpan Wib = TimeSpan.FromHours(7);
    private static readonly CultureInfo Indonesian = CultureInfo.GetCultureInfo("id-ID");

    // Labels and colours follow the team prototype (Prototipe DealerTrack.html).
    // NOTE: docs/04 lists different labels (Siap Gudang, Dikemas, Selesai); conflict C19 in WAREHOUSE-PLAN.md.
    public static string StatusLabel(string? status) => status switch
    {
        "SUBMITTED" => "Menunggu konfirmasi",
        "PROCESSING" => "Diproses",
        "READY_FOR_FULFILLMENT" => "Dikonfirmasi",
        "PACKING" => "Sedang dikemas",
        "SHIPPED" => "Dikirim",
        "DELIVERED" => "Diterima",
        "REJECTED" => "Ditolak",
        null => "Dibuat",
        _ => status
    };

    public static string StatusClass(string? status) => status switch
    {
        "SUBMITTED" => "status-dot-submitted",
        "READY_FOR_FULFILLMENT" => "status-dot-ready",
        "PACKING" => "status-dot-packing",
        "SHIPPED" => "status-dot-shipped",
        "DELIVERED" => "status-dot-delivered",
        "REJECTED" => "status-dot-rejected",
        _ => "status-dot-other"
    };

    public static string Time(DateTimeOffset value) => value.ToOffset(Wib).ToString("d MMM yyyy, HH.mm", Indonesian) + " WIB";

    /// <summary>Same rule as the API (contract: trim, upper ASCII, ^SIM-[A-Z0-9]{6,20}$). The API re-validates; this only gives a quicker message.</summary>
    /// <remarks>TODO(spec-07 C2): spec format (8–20 [A-Z0-9], no "SIM-") waits for a team decision.</remarks>
    public static string NormalizeTracking(string? value)
    {
        var trimmed = (value ?? "").Trim();
        return trimmed.All(char.IsAscii) ? trimmed.ToUpperInvariant() : trimmed;
    }

    public static bool IsValidTracking(string value) => TrackingPattern().IsMatch(value);

    [GeneratedRegex("^SIM-[A-Z0-9]{6,20}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 100)]
    private static partial Regex TrackingPattern();

    public static string? DoneMessage(string? done) => done switch
    {
        "packed" => "Order sedang dikemas.",
        "shipped" => "Order dikirim. Nomor resi tersimpan.",
        "delivered" => "Order selesai (diterima). Status ini final.",
        _ => null
    };
}
