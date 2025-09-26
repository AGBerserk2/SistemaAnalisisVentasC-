// Customer.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Persistence.Entities
{
    public class Customers
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CustomerID { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? Email { get; set; } = null!;
        public string? Phone { get; set; } = null!;
        public string? City { get; set; } = null!;
        public string? Country { get; set; } = null!;

        // Relación con DataSource
        // public int? SourceID { get; set; }  // Nullable para permitir clientes sin fuente
        public DataSource? dataSource { get; set; } = null!;

        public ICollection<Orders>? Orders { get; set; } = new List<Orders>();
    }
}
