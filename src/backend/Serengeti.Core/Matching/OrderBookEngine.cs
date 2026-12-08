using Serengeti.Core.Orders;
using Serengeti.Core.OrderBook;
public class OrderBookEngine
{
    private readonly Dictionary<string, OrderBook> books = new(); // indexer par symbol

    // retrouver orderBook correspondant au symbol
    private OrderBook GetBook(string symbol)
    {
        return books[symbol];
    }
    public void Process(OrderCommand command){
        switch (command.Action){
            
            case OrderCommandAction.Cancel:
                
            break;

            case OrderCommandAction.Submit:
            break;

            case OrderCommandAction.Replace:
            break;
        }


    }

}
