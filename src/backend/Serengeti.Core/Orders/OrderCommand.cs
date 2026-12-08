namespace Serengeti.Core.Orders
{
    public class OrderCommand
    {
        public int Sequence { get; }
        public string AccountId  { get; }
        public string GroupId  { get; }
        public string Symbol  { get; }
        public string OrderId  { get; }
        public string ReservationId  { get; }
        public Action Action  { get; }
        public OrderRequest Request  { get; }
        public OrderAmendment Amendment  { get; }
        public DateTime AcceptedAt { get; }

        public OrderCommand(int sequence, string accountId, string groupId, string symbol, string orderId, string reservationId, Action action, OrderResquest request, OrderAmendment amendment, DateTime acceptedAt)
		{      
            if(sequence <= 0)
				throw new ArgumentOutOfRangeException(nameof(sequence));
			Sequence = sequence ?? throw new ArgumentException("Sequence must be positive.", nameof(sequence));
			
			if(string.IsNullOrWhiteSpace(accountId))
				throw new ArgumentException("AccountId is mandatory.", nameof(accountId));
            AccountId = accountId;
			
			if(string.IsNullOrWhiteSpace(groupId))
				throw new ArgumentException("GroupId is mandatory.", nameof(groupId));
      		GroupId = groupId;

			if(string.IsNullOrWhiteSpace(symbol))
            	throw new ArgumentException("Symbol is mandatory.", nameof(symbol));
			Symbol = symbol;
            
			if(string.IsNullOrWhiteSpace(orderId))
				throw new ArgumentException("OrderId is mandatory.", nameof(orderId));
			OrderId = orderId;
            
			if(string.IsNullOrWhiteSpace(reservationId))			
				throw new ArgumentException("ReservationId is mandatory.", nameof(reservationId));
			ReservationId = reservationId;
			
			if(action is null)
            	throw new ArgumentException("Action is mandatory.", nameof(action));
			Action = action;

			if(request is null)
				throw new ArgumentException("Request is mandatory.", nameof(request));
            Request = request;

            if(amendment is null)
				throw new ArgumentException("Amendment is mandatory.", nameof(amendment));
			Amendment = amendment;        

			if(acceptedAt is null)
				throw new ArgumentException("AcceptedAt is mandatory.", nameof(acceptedAt));
			AcceptedAt = acceptedAt;
        }

    }
}
