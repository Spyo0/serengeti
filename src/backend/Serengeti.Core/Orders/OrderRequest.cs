namespace Serengeti.Core.Orders{
    public class OrderRequest{
        public string Symbol { get; }
        public Side Side { get; }
        public OrderType Type { get; }
        public int Quantity { get; }
        public decimal LimitPrice { get; }
        public string RequestId { get; }

        public OrderRequest(
            string symbol,
            Side side,
            OrderType type,
            int quantity,
            decimal limitPrice,
            string requestId
        ){
            if (string.IsNullOrWhiteSpace(symbol))
                throw new ArgumentException("Symbol mandatory.", nameof(symbol));
            
            if (string.IsNullOrWhiteSpace(requestId))
                throw new ArgumentException("RequestId mandatory.", nameof(requestId));
            
            if(quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantity),"Quantity must be superior to 0.");
            
            if (type == OrderType.LIMIT && limitPrice <= 0)
                throw new ArgumentOutOfRangeException(nameof(limitPrice),"LimitPrice must be superior to 0.");
             
            Symbol = symbol;
            Side = side;
            Quantity = quantity;
            LimitPrice = limitPrice;
            Type = type;
            RequestId = requestId;
        }

    }

}
