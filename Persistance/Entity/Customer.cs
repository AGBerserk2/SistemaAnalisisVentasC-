// Customer.cs
using System.Collections.Generic;

namespace Persistence.Entities
{
    public class Customer
    {
        public int CustomerID { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? Email { get; set; } = null!;
        public string? Phone { get; set; } = null!;
        public string City { get; set; } = null!;
        public string Country { get; set; } = null!;

        // Relación con DataSource
        public int? SourceID { get; set; }  // Nullable para permitir clientes sin fuente

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
