using Serengeti.Core.Orders;

namespace Serengeti.Core.OrderBook;

public class LimitLevel
{
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public LinkedList<Order> Orders { get; } = new();
}

public readonly record struct LocationInfo(
    Side Side,
    LimitLevel Level,
    LinkedListNode<Order> OrderNode
);

public class OrderBook
{
    private readonly SortedDictionary<decimal, LimitLevel> bidQueue = new(
        Comparer<decimal>.Create(static (a, b) => b.CompareTo(a))
    );
    private readonly SortedDictionary<decimal, LimitLevel> askQueue = new();
    private readonly Dictionary<string, LocationInfo> ordersMap = new();

    public void Submit(OrderCommand command)
    {
        var req = command.Request;
        var incomingOrder = new Order(
            orderId: Guid.NewGuid().ToString(),
            accountId: command.AccountId,
            symbol: req.Symbol,
            side: req.Side,
            type: req.Type,
            quantity: req.Quantity,
            limitPrice: req.LimitPrice
        );

        switch (incomingOrder.Side)
        {
            case Side.BUY:
                ProcessOrder(
                    incomingOrder,
                    askQueue,
                    bidQueue,
                    static (incomingPrice, levelPrice) => incomingPrice >= levelPrice
                );
                break;
            case Side.SELL:
                ProcessOrder(
                    incomingOrder,
                    bidQueue,
                    askQueue,
                    static (incomingPrice, levelPrice) => incomingPrice <= levelPrice
                );
                break;
        }
    }

    private void ProcessOrder(
        Order incomingOrder,
        SortedDictionary<decimal, LimitLevel> matchingQueue,
        SortedDictionary<decimal, LimitLevel> restingQueue,
        Func<decimal, decimal, bool> priceCrosses
    )
    {
        while (matchingQueue.Count > 0 && incomingOrder.RemainingQuantity > 0)
        {
            var (levelPrice, level) = matchingQueue.First();
            if (
                incomingOrder.Type == OrderType.LIMIT
                && !priceCrosses(incomingOrder.LimitPrice, levelPrice)
            )
                break;

            var orderNode = level.Orders.First;
            while (orderNode is not null && incomingOrder.RemainingQuantity > 0)
            {
                var nextNode = orderNode.Next;
                var restingOrder = orderNode.Value;
                int tradedQty = Math.Min(
                    incomingOrder.RemainingQuantity,
                    restingOrder.RemainingQuantity
                );

                incomingOrder.Fill(tradedQty);
                restingOrder.Fill(tradedQty);
                level.Quantity -= tradedQty;

                if (restingOrder.RemainingQuantity == 0)
                {
                    ordersMap.Remove(restingOrder.OrderId);
                    level.Orders.Remove(orderNode);
                }

                orderNode = nextNode;
            }

            if (level.Orders.Count == 0)
            {
                matchingQueue.Remove(levelPrice);
            }
        }

        if (incomingOrder.RemainingQuantity > 0 && incomingOrder.Type == OrderType.LIMIT)
        {
            if (!restingQueue.TryGetValue(incomingOrder.LimitPrice, out var level))
            {
                level = new LimitLevel { Price = incomingOrder.LimitPrice };
                restingQueue[incomingOrder.LimitPrice] = level;
            }

            level.Quantity += incomingOrder.RemainingQuantity;
            var insertedNode = level.Orders.AddLast(incomingOrder);
            ordersMap[incomingOrder.OrderId] = new LocationInfo(
                incomingOrder.Side,
                level,
                insertedNode
            );
        }
    }
}
