using System.IO;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Persistence.Entities;


namespace Persistance.Entity
{
    public class Category
    {
        [Key]
        public int CategoryID { get; set; }
        public string? Name { get; set; }
        public List<Product> Products { get; set; } = new();
    }
}