namespace _8bits.Models
{
    public class Order      //for orders.
    {
        public int Id { get; set; }
        public required string UserId { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public decimal TotalPrice { get; set; }

        public virtual List<OrderItem>? OrderItems { get; set; }
    }
}
