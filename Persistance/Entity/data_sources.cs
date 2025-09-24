using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Persistence.Entities
{
    [Table("data_sources")] // 🔹 Mapea la clase DataSource a la tabla data_sources
    public class DataSource
    {
        [Key]
        public int SourceID { get; set; }  // Primary Key
        [Required]
        public string FileName { get; set; } = null!;
        [Required]
        public string FileType { get; set; } = null!;
        [Required]
        public string FilePath { get; set; } = null!;
        public string? Description { get; set; } = null!;

        // Relaciones opcionales
        public ICollection<Customer>? Customers { get; set; }
        public ICollection<Product>? Products { get; set; }
    }
}
