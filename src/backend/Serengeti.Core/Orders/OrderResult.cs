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
        if(outcome is null)
			throw new ArgumentException("Outcome is mandatory.", nameof(outcome));
		Outcome = outcome;
		
		if(string.IsNullOrWhiteSpace(orderId))
			throw new ArgumentException("Order Id is mandatory", nameof(OrderId));
        OrderId = orderId;

		if(string.IsNullOrWhiteSpace(orderStatus))
			throw new ArgumentException("Order Status is mandatory", nameof(orderStatus));
        OrderStatus = orderStatus;

 		if(filledQuantity <= 0)
        	throw new ArgumentException("Filled Quantity is mandatory", nameof(filledQuantity));
		FilledQuantity = filledQuantity;
        
		if(remainingQuantity <= 0);
			throw new ArgumentException("Remaining Quantity is mandatory", nameof(remainingQuantity));
		RemaineQuantity = relineQuantity
        
		if(string.IsNullOrWhiteSpace(rejectionReason))
			throw new ArgumentException("Rejection Reason is mandatory", nameof(rejectionReason));	
		RejectionReason = rejectionReason;
    }
}