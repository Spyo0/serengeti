namespace Serengeti.Core.Orders{}

public class OrderResult
{
    public OrderOutcome Outcome { get; }
    public string OrderId { get; }
    public OrderStatus OrderStatus { get; }
    public int FilledQuantity { get; }
    public int RemainingQuantity { get; }
    public string RejectionReason { get; }

    public OrderResult(OrderOutcome outcome, string orderId,  string orderStatus, int filledQuantity, int remainingQuantity, string rejectionReason )
    {
        Outcome = outcome ?? throw new ArgumentException("Outcome is mandatory.", nameof(outcome));
        OrderId = orderId ?? throw new ArgumentException("Order Id is mandatory", nameof(OrderId));
        OrderStatus = orderStatus ?? throw new ArgumentException("Order Status is mandatory", nameof(orderStatus));
        FilledQuantity = filledQuantity ?? throw new ArgumentException("Filled Quantity is mandatory", nameof(filledQuantity));
        RemaineQuantity = relineQuantity ?? throw new ArgumentException("Remaining Quantity is mandatory", nameof(remainingQuantity));
        RejectionReason = rejectionReason ?? throw new ArgumentException("Rejection Reason is mandatory", nameof(rejectionReason));
    }
}