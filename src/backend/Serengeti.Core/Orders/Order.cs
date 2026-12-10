namespace Serengeti.Core.Orders
{
    public class Order
    {
        public string OrderId { get; }
        public string AccountId { get; }
        public Side Side { get; }
        public OrderType Type { get; }
        public string Symbol { get; }
        public int Quantity { get; }
        public int FilledQuantity { get; private set; }
        public decimal LimitPrice { get; }
        public OrderStatus Statut { get; private set; }
        public DateTime CreatedAt { get; }
        public int RemainingQuantity => Quantity - FilledQuantity;

        public Order(
            string orderId,
            string accountId,
            string symbol,
            Side side,
            OrderType type,
            int quantity,
            decimal limitPrice
        )
        {
            if (string.IsNullOrWhiteSpace(orderId))
                throw new ArgumentException("OrderId mandatory.", nameof(orderId));

            if (string.IsNullOrWhiteSpace(accountId))
                throw new ArgumentException("AccountId mandatory.", nameof(accountId));

            if (string.IsNullOrWhiteSpace(symbol))
                throw new ArgumentException("Symbol mandatory.", nameof(symbol));

            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(quantity),
                    "Quantity must be superior to 0."
                );

            if (type == OrderType.LIMIT && limitPrice <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(limitPrice),
                    "LimitPrice must be superior to 0."
                );

            OrderId = orderId;
            AccountId = accountId;
            Symbol = symbol;
            Side = side;
            Type = type;
            Quantity = quantity;
            FilledQuantity = 0;
            LimitPrice = limitPrice;
            Statut = OrderStatus.OPEN;
            CreatedAt = DateTime.UtcNow;
        }

        public void Fill(int quantity)
        {
            FilledQuantity += quantity;
            Statut = RemainingQuantity == 0 ? OrderStatus.FILLED : OrderStatus.PARTIALLY_FILLED;
        }
    }
}
