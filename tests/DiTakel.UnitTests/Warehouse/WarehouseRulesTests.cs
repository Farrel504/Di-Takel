using DiTakel.Application.Modules.Fulfillment;
using DiTakel.Domain.Modules.Ordering;
using DiTakel.Web.Areas.Warehouse.Models;

namespace DiTakel.UnitTests.Warehouse;

/// <summary>Pure rules. Test IDs: repo ST-16/ST-20/ST-21; group SR-10, SR-14, TM-05, TM-21; spec BR-15/BR-16.</summary>
public sealed class WarehouseRulesTests
{
    [Theory]
    [InlineData("SIM-DEMO001", "SIM-DEMO001")]
    [InlineData("  sim-demo001 ", "SIM-DEMO001")]
    [InlineData("SIM-ABCDEFGHIJKLMNOPQRST", "SIM-ABCDEFGHIJKLMNOPQRST")] // 20 chars after prefix
    public void TrackingValidAfterTrimAndUpper(string input, string expected)
    {
        var normalized = TrackingNumber.Normalize(input);
        Assert.Equal(expected, normalized);
        Assert.True(TrackingNumber.IsValid(normalized));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("abc")]
    [InlineData("SIM-12")]                      // too short (spec FT-F data)
    [InlineData("SIM-ABCDEFGHIJKLMNOPQRSTU")]   // 21 chars after prefix
    [InlineData("XYZ-123456")]
    [InlineData("SIM-DEMO 001")]
    [InlineData("SIM-DEMO_001")]
    [InlineData("SIM-DEMOı01")]                 // non-ASCII must not fold into a valid number
    [InlineData("SIM-DEMO001<script>")]
    public void TrackingInvalid(string input) => Assert.False(TrackingNumber.IsValid(TrackingNumber.Normalize(input)));

    [Fact]
    public void TrackingSpec07ExampleIsRejectedByRepoContractUntilTeamDecides()
    {
        // Documents conflict C2 in WAREHOUSE-PLAN.md. Flip this test if the team adopts the spec-07 format.
        Assert.False(TrackingNumber.IsValid(TrackingNumber.Normalize("SIM2026000123")));
    }

    [Theory]
    [InlineData("AAAAAAAAAAE=", true)]
    [InlineData("AAAAAAAAAAA", false)]
    [InlineData("AAAAAAAAAAAAAAA=", false)]
    [InlineData("not-base64!!", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void RowVersionMustBeBase64Of8Bytes(string? value, bool ok) => Assert.Equal(ok, RowVersionCodec.TryDecode(value, out _));

    public static TheoryData<OrderStatus, WarehouseCommand, bool> TransitionMatrix()
    {
        var data = new TheoryData<OrderStatus, WarehouseCommand, bool>();
        foreach (var status in Enum.GetValues<OrderStatus>())
        foreach (var command in Enum.GetValues<WarehouseCommand>())
        {
            var allowed = (status, command) is (OrderStatus.ReadyForFulfillment, WarehouseCommand.Pack)
                or (OrderStatus.Packing, WarehouseCommand.Ship)
                or (OrderStatus.Shipped, WarehouseCommand.Deliver);
            data.Add(status, command, allowed);
        }
        return data;
    }

    [Theory]
    [MemberData(nameof(TransitionMatrix))]
    public void OnlyTheNextStepIsAllowedNoSkipNoBackNoActionAfterDelivered(OrderStatus status, WarehouseCommand command, bool expected) =>
        Assert.Equal(expected, WarehouseTransitions.IsAllowed(status, command));

    [Theory]
    [InlineData(OrderStatus.Submitted, false)]
    [InlineData(OrderStatus.Processing, false)]
    [InlineData(OrderStatus.Rejected, false)]
    [InlineData(OrderStatus.ReadyForFulfillment, true)]
    [InlineData(OrderStatus.Packing, true)]
    [InlineData(OrderStatus.Shipped, true)]
    [InlineData(OrderStatus.Delivered, true)]
    public void WarehouseSeesOnlyOrdersAfterHandoff(OrderStatus status, bool visible) => Assert.Equal(visible, WarehouseScope.IsVisible(status));

    [Theory]
    [InlineData(null, true)]
    [InlineData("", true)]
    [InlineData("SHIPPED", true)]
    [InlineData("DELIVERED", true)]
    [InlineData("PACKING", false)]
    [InlineData("shipped", false)]
    [InlineData("SUBMITTED", false)]
    public void ShipmentFilterIsAnAllowlist(string? value, bool ok) => Assert.Equal(ok, WireStatus.TryParseShipmentFilter(value, out _));

    [Theory]
    [InlineData(" sim-demo001 ", true)]
    [InlineData("SIM-12", false)]
    [InlineData("SIM-DEMOı01", false)]
    public void WebTrackingCheckMatchesApiRule(string input, bool ok)
    {
        Assert.Equal(ok, WarehouseDisplay.IsValidTracking(WarehouseDisplay.NormalizeTracking(input)));
        Assert.Equal(ok, TrackingNumber.IsValid(TrackingNumber.Normalize(input)));
    }

    [Fact]
    public void WebTimeIsShownInWIB()
    {
        var text = WarehouseDisplay.Time(new DateTimeOffset(2026, 12, 18, 17, 30, 0, TimeSpan.Zero));
        Assert.Contains("19", text, StringComparison.Ordinal);       // next day in WIB
        Assert.Contains("00.30", text, StringComparison.Ordinal);       // id-ID time like the prototype
        Assert.EndsWith("WIB", text, StringComparison.Ordinal);
    }
}
