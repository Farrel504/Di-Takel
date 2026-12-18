using DiTakel.Domain.Modules.Ordering;

namespace DiTakel.ContractTests;

public sealed class OrderStateMachineTests
{
    [Theory]
    [InlineData(null, OrderStatus.Submitted)]
    [InlineData(OrderStatus.Submitted, OrderStatus.Processing)]
    [InlineData(OrderStatus.Submitted, OrderStatus.Rejected)]
    [InlineData(OrderStatus.Processing, OrderStatus.ReadyForFulfillment)]
    [InlineData(OrderStatus.Processing, OrderStatus.Rejected)]
    [InlineData(OrderStatus.ReadyForFulfillment, OrderStatus.Packing)]
    [InlineData(OrderStatus.Packing, OrderStatus.Shipped)]
    [InlineData(OrderStatus.Shipped, OrderStatus.Delivered)]
    public void AllowsCanonicalTransition(OrderStatus? from, OrderStatus to) => Assert.True(OrderStateMachine.CanTransition(from, to));

    [Theory]
    [InlineData(OrderStatus.Submitted, OrderStatus.Packing)]
    [InlineData(OrderStatus.Rejected, OrderStatus.Processing)]
    [InlineData(OrderStatus.Delivered, OrderStatus.Shipped)]
    [InlineData(OrderStatus.Shipped, OrderStatus.Processing)]
    public void RejectsSkippedOrTerminalTransition(OrderStatus from, OrderStatus to) => Assert.False(OrderStateMachine.CanTransition(from, to));
}
