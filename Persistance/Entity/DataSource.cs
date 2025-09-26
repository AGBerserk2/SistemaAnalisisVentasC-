using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Persistence.Entities
{
    public class DataSource
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int SourceID { get; set; }
        [Required]
        public string FileName { get; set; } = null!;
        [Required]
        public string FileType { get; set; } = null!;
        [Required]
        public string FilePath { get; set; } = null!;
        public string? Description { get; set; }

        // Relaciones opcionales
        public ICollection<Customers>? Customers { get; set; }
        public ICollection<Product>? Products { get; set; }
        public ICollection<Orders>? Orders { get; set; }
        public ICollection<order_details>? OrderDetails { get; set; }
    }
}
