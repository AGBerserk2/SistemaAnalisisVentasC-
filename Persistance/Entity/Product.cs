using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Persistance.Entity;
namespace Persistence.Entities
{
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ProductID { get; set; }
        public string ProductName { get; set; } = null!;
        public int CategoryID { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }

        // Relación con DataSource
        public Category Category { get; set; }
        public ICollection<Orders>? Orders { get; set; } = new List<Orders>();
        public DataSource? DataSource { get; set; }

        public ICollection<order_details>? OrderDetails { get; set; } = new List<order_details>();
    }
}
