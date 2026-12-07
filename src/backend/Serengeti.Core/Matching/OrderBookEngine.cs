
public class OrderbookEngine
{
    private readonly Dictionary<string, OrderBook> books = new(); // classer par symbol

    // orderBook par symbol
    private OrderBook GetBook(string symbol)
    {
        return books[symbol];
    }
}
