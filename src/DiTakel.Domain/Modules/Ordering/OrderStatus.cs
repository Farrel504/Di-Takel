namespace DiTakel.Domain.Modules.Ordering;

public enum OrderStatus
{
    Submitted,
    Processing,
    ReadyForFulfillment,
    Packing,
    Shipped,
    Delivered,
    Rejected
}

public static class OrderStateMachine
{
    public static bool CanTransition(OrderStatus? current, OrderStatus next) => current switch
    {
        null => next == OrderStatus.Submitted,
        OrderStatus.Submitted => next is OrderStatus.Processing or OrderStatus.Rejected,
        OrderStatus.Processing => next is OrderStatus.ReadyForFulfillment or OrderStatus.Rejected,
        OrderStatus.ReadyForFulfillment => next == OrderStatus.Packing,
        OrderStatus.Packing => next == OrderStatus.Shipped,
        OrderStatus.Shipped => next == OrderStatus.Delivered,
        _ => false
    };
}
