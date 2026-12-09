namespace Serengeti.Core.Orders{
    public class OrderAmendment{
        public int NewTotalQuantity;
        public decimal LimitPrice;

        public OrderAmendment(
            int newTotalQuantity,
            decimal limitPrice
        ){
            if(newTotalQuantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(newTotalQuantity),"NewTotalQuantity must be superior to 0.");
            NewTotalQuantity = newTotalQuantity;
            LimitPrice = limitPrice;
        }
    }

}