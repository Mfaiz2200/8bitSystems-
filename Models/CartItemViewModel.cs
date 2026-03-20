namespace _8bits.Models
{
    public class CartItemViewModel          //needed to fetch data for each item within the cart.
    {
        public int CartId { get; set; }
        public int ProductId { get; set; }
        public required string ProductName { get; set; }
        public required string Brand { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }

}
