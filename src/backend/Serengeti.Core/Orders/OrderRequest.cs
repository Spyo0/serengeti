namespace Serengeti.Core.Orders{
    public class OrderRequest{
        string Symbol { get; }
        Side Side { get; }
        OrderType Type { get; }
        int Quantity { get; }
        decimal LimitPrice { get; }
        string RequestId { get; }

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
