namespace Serengeti.Core.Orders{}

public class OrderResult
{
    public OrderOutcome Outcome { get; }
    public string OrderId { get; }
    public OrderStatus OrderStatus { get; }
    public int FilledQuantity { get; }
    public int RemainingQuantity { get; }
    public string RejectionReason { get; }

    public OrderResult(OrderOutcome Outcome, string OrderId,  string OrderStatus, int FilledQuantity, int RemainingQuantity, string RejectionReason )
    {
        if (Outcome is null)
        {
            throw new ArgumentException("Outcome is mandatory", nameof(Outcome));
        }
        if (string.isNullOrWhiteSpace(OrderId))
        {
            throw new ArgumentException("Order Id is mandatory", nameof(OrderId));
        }
        if (OrderStatus is null)
        {
            throw new ArgumentException("Order Status is mandatory", nameof(OrderStatus));
        }
        if (FilledQuantity is null)
        {
            throw new ArgumentException("Filled Quantity is mandatory", nameof(FilledQuantity));
        }
        if (RemainingQuantity is null)
        {
            throw new ArgumentException("Remaining Quantity is mandatory", nameof(RemainingQuantity));
        }
        if (string.isNullOrWhiteSpace(RejectionReason))
        {
            throw new ArgumentException("Rejection Reason is mandatory", nameof(RejectionReason));
        }
        
        this.Outcome = Outcome;
        this.OrderId = OrderId;
        this.OrderStatus = OrderStatus;
        this.FilledQuantity = FilledQuantity;
        this.RemaineQuantity = relineQuantity;
        this.RejectionReason = RejectionReason;
    }
}