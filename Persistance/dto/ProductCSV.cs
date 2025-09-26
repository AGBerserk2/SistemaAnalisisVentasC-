namespace Persistence.dto;
public class ProductCsv
{
    public int ProductID { get; set; }
    public string ProductName { get; set; }
    public string Category { get; set; }  // <- aquí viene el texto de categoría
    public decimal Price { get; set; }
    public int Stock { get; set; }
}
