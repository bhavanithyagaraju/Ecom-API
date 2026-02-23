namespace ECom_API.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? ProductDescription { get; set; }
        public int Amount { get; set; }
        public int CreatedId { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? UpdatedId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Order Order { get; set; }
    }
}
