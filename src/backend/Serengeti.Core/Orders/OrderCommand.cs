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
			Sequence = sequence ?? throw new ArgumentException("Sequence is mandatory.", nameof(sequence));
            AccountId = accountId ?? throw new ArgumentException("AccountId is mandatory.", nameof(accountId));
            GroupId = groupId ?? throw new ArgumentException("GroupId is mandatory.", nameof(groupId));
            Symbol = symbol ?? throw new ArgumentException("Symbol is mandatory.", nameof(symbol));
            OrderId = orderId ?? throw new ArgumentException("OrderId is mandatory.", nameof(orderId));
            ReservationId = reservationId ??  throw new ArgumentException("ReservationId is mandatory.", nameof(reservationId));
            Action = action ?? throw new ArgumentException("Action is mandatory.", nameof(action));
            Request = request ?? throw new ArgumentException("Request is mandatory.", nameof(request));
            Amendment = amendment ?? throw new ArgumentException("Amendment is mandatory.", nameof(amendment));
            AcceptedAt = acceptedAt ?? throw new ArgumentException("AcceptedAt is mandatory.", nameof(acceptedAt));

        }

    }
}
