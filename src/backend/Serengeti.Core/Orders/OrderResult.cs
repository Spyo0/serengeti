namespace Serengeti.Core.Orders;

public class OrderResult
{
    public OrderOutcome Outcome { get; }
    public string? OrderId { get; }
    public OrderStatus? OrderStatus { get; }
    public int? FilledQuantity { get; }
    public int? RemainingQuantity { get; }
    public string? RejectionReason { get; }

    public OrderResult(
        OrderOutcome outcome,
        string? orderId,
        OrderStatus? orderStatus,
        int? filledQuantity,
        int? remainingQuantity,
        string? rejectionReason)
    {
        Outcome = outcome;
        OrderId = orderId;
        OrderStatus = orderStatus;
        FilledQuantity = filledQuantity;
        RemainingQuantity = remainingQuantity;
        RejectionReason = rejectionReason;
    }
}
