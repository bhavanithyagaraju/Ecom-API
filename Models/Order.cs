namespace ECom_API.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string OrderRef { get; set; } = string.Empty;
        public int? ProductId { get; set; }
        public int? CustomerId { get; set; }
        public int CreatedId { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? UpdatedId { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public ICollection<Product> Products { get; set; }
    }
}
    