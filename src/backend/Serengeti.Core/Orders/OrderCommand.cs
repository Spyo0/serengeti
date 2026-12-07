namespace Serengeti.Core.Orders
{
    public class OrderCommand
    {
        public int Sequence { get; };
        public string AccountId  { get; };
        public string GroupId  { get; };
        public string Symbol  { get; };
        public string OrderId  { get; };
        public string ReservationId  { get; };
        public Action Action  { get; };
        public OrderRequest Request  { get; };
        public OrderAmendment Amendment  { get; };
        public DateTime AcceptedAt { get; };

        public OrderCommand(int Sequence, string AccountId, string GroupId, string Symbol, string OrderId, string ReservationId, Action Action, OrderResquest Request, OrderAmendment Amendment, DateTime AcceptedAt){

            if (Sequence is null)
            {
                throw new ArgumentException("Sequence is mandatory", nameof(Sequence));
            }
            if (string.isNullOrWhiteSpace(AccountId))
            {
                throw new ArgumentException("AccountId is mandatory", nameof(AccountId));
            }
            if (string.isNullOrWhiteSpace(GroupId))
            {
                throw new ArgumentException("GroupId is mandatory", nameof(GroupId));
            }
            if (string.isNullOrWhiteSpace(Symbol))
            {
                throw new ArgumentException("Symbol is mandatory", nameof(Symbol));
            }
            if (string.isNullOrWhiteSpace(OrderId))
            {
                throw new ArgumentException("OrderId is mandatory", nameof(OrderId));
            }
            if (string.isNullOrWhiteSpace(ReservationId))
            {
                throw new ArgumentException("ReservztionId is mandatory", nameof(ReservationId));
            }
            if (Action is null)
            {
                throw new ArgumentException("Action is mandatory", nameof(Action));
            }
            if (Request is null)
            {
                throw new ArgumentException("Request is mandatory", nameof(Request));
            }
            if (Amendment is null)
            {
                throw new ArgumentException("Amendment is mandatory", nameof(Amendment));
            }
            if (AcceptedAt is null)
            {
                throw new ArgumentException("AcceptedAt is mandatory", nameof(AcceptedAt));
            }
            this.Sequence = Sequence
            this.AccountId = AccountId;
            this.GroupId = GroupId;
            this.Symbol = Symbol;
            this.OrderId = OrderId;
            this.ReservationId = ReservationId;
            this.Action = Action;
            this.Request = Request;
            this.Amendment = Amendment;
            this.AcceptedAt = AcceptedAt;
        }

    }
}
