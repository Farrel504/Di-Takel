using System.ComponentModel.DataAnnotations;

namespace DiTakel.Contracts.V1.Warehouse;

/// <summary>Body of WarehouseDeliver (T08 / spec 07 FR-13.2). Replaces Command for this operation; a body with only rowVersion is still valid.
/// The delivered time stays server-set (DeliveredUtc).</summary>
public sealed record Deliver(
    [Required, RegularExpression("^[A-Za-z0-9+/]{11}=$")] string RowVersion,
    [MaxLength(100)] string? RecipientName = null);

/// <summary>Allowed simulated couriers (spec 07 MSG-53). Fictional names only.</summary>
public static class WarehouseCouriers
{
    public static readonly IReadOnlyList<string> All = ["Kurir Simulasi A", "Kurir Simulasi B", "Kurir Simulasi C"];
}
