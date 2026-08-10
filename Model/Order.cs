namespace Lumel_Backend.Model
{
    public class Order
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public decimal Amount { get; set; }
        public int ProductId { get; set; }
        public int CategoryId { get; set; }
        public int RegionId { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
    }
}
