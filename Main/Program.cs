using Persistence.Context;
using Persistence.Entities;
using Persistence.Services;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Pipeline ETL Iniciado ===");
        string customerFile = @"C:\Users\Angel\OneDrive\Desktop\Archivo CSV Análisis de Ventas-20250923\customers.csv";
        string productFile = @"C:\Users\Angel\OneDrive\Desktop\Archivo CSV Análisis de Ventas-20250923\products.csv";

        var csvService = new CsvService();

        using (var context = new AppDbContext())
        {
            // Registrar fuentes de datos
            var sourceCustomers = new DataSource
            {
                FileName = Path.GetFileName(customerFile),
                FileType = "CSV",
                FilePath = Path.GetFullPath(customerFile),
                Description = "Carga inicial de clientes"
            };

            var sourceProducts = new DataSource
            {
                FileName = Path.GetFileName(productFile),
                FileType = "CSV",
                FilePath = Path.GetFullPath(productFile),
                Description = "Carga inicial de productos"
            };

            context.DataSources.AddRange(sourceCustomers, sourceProducts);
            context.SaveChanges();

            // Leer CSV y asignar SourceID automáticamente
            var customers = csvService.LeerCustomers(customerFile, sourceCustomers.SourceID);
            var products = csvService.LeerProducts(productFile, sourceProducts.SourceID);

            // Guardar en la base de datos
            context.Customers.AddRange(customers);
            context.Products.AddRange(products);
            context.SaveChanges();
        }

        Console.WriteLine("=== Pipeline ETL Finalizado ===");
    }
}
