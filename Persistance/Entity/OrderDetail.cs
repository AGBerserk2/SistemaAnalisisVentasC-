namespace Persistence.Entities
{
    public class OrderDetail
    {
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }

        // Relaciones
        public Order Order { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}
