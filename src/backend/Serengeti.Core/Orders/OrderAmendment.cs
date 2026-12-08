namespace Serengeti.Core.Orders{
    public class OrderAmendment{
        int NewTotalQuantity;
        decimal LimitPrice;

        public OrderAmendment(
            int newTotalQuantity,
            decimal limitPrice
        ){
            if(newTotalQuantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(newTotalQuantity),"NewTotalQuantity must be superior to 0.");
            LimitPrice = limitPrice;
        }
    }

}