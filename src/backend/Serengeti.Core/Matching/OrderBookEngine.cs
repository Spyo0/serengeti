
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
            
            case "Cancel":
                
            break;

            case "Submit":
            break;

            case "Replace":
            break;
        }


    }

}
