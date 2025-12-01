namespace OrderManagementApi.Models
{
    public class OrderCreateDto
    {
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}

