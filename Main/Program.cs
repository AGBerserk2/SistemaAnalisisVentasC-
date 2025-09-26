using Persistence.Context;
using Persistence.Entities;
using CsvHelper;
using System.Globalization;
using Persistance.Entity;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Pipeline ETL Iniciado ===");
        string customerFile = @"C:\Users\Angel\OneDrive\Desktop\Archivo CSV Análisis de Ventas-20250923\customers.csv";
        string productFile = @"C:\Users\Angel\OneDrive\Desktop\Archivo CSV Análisis de Ventas-20250923\products.csv";
        string orderFile = @"C:\Users\Angel\OneDrive\Desktop\Archivo CSV Análisis de Ventas-20250923\orders.csv";
        string orderDetailFile = @"C:\Users\Angel\OneDrive\Desktop\Archivo CSV Análisis de Ventas-20250923\order_details.csv";

        var csvService = new Persistance.Services.CsvService();
        var productosCsv = csvService.LeerProducts(productFile);
        var CustomersCSV = csvService.LeerCustomers(customerFile);
        var OrdersCSV = csvService.LeerOrders(orderFile);
        var OrderDetailsCSV = csvService.LeerOrderDetails(orderDetailFile);
        var CategoriesCSV = csvService.FiltrarCategories(productFile);

        using (var context = new AppDbContext())
        {
            // Crear DataSources
            var dataSource = new DataSource
            {
                SourceID = 1,
                FileName = "products.csv",
                FileType = "csv",
                FilePath = productFile,
                Description = "Datos de productos"
            };
            var dataSourceCustomer = new DataSource
            {
                SourceID = 2,
                FileName = "customers.csv",
                FileType = "csv",
                FilePath = customerFile,
                Description = "Datos de clientes"
            };
            var dataSourceOrder = new DataSource
            {
                SourceID = 3,
                FileName = "orders.csv",
                FileType = "csv",
                FilePath = orderFile,
                Description = "Datos de pedidos"
            };
            var dataSourceOrderDetail = new DataSource
            {
                SourceID = 4,
                FileName = "order_details.csv",
                FileType = "csv",
                FilePath = orderDetailFile,
                Description = "Datos de detalles de pedidos"
            };
            context.DataSources.AddRange(dataSource, dataSourceCustomer, dataSourceOrder, dataSourceOrderDetail);
            context.SaveChanges();


            var categoriasUnicas = CategoriesCSV
                       .Select(p => p.Category.Trim()) // texto de categoría
                       .Distinct()
                       .Select(name => new Category { Name = name }) // eliminar espacios
                       .ToList();

            context.Category.AddRange(categoriasUnicas);
            context.SaveChanges();

            var sourceProducts = context.DataSources.FirstOrDefault(ds => ds.SourceID == 1);

            var productos = CategoriesCSV
        .GroupBy(p => p.ProductID)
        .Select(g => g.First())
        .Select(p => new Product
        {
            ProductID = p.ProductID,
            ProductName = p.ProductName,
            Price = p.Price,
            Stock = p.Stock,
            CategoryID = context.Category.FirstOrDefault(c => c.Name == p.Category).CategoryID,
            DataSource = sourceProducts  // FK si existe
        }).ToList();
            context.Products.AddRange(productos);
            context.SaveChanges();


            var source = context.DataSources.FirstOrDefault(ds => ds.SourceID == 2);

            var customers = CustomersCSV
                            .Select(c => new Customers
                            {
                                CustomerID = c.CustomerID,
                                FirstName = c.FirstName,
                                LastName = c.LastName,
                                Email = c.Email,
                                Phone = c.Phone,
                                City = c.City,
                                Country = c.Country,
                                dataSource = source  // null si no existe
                            }).ToList();

            context.Customers.AddRange(customers);
            context.SaveChanges();


            var sourceOrders = context.DataSources.FirstOrDefault(ds => ds.SourceID == 3);

            // Obtener todos los CustomerID válidos que ya existen en la BD
            var existingCustomerIds = context.Customers
                                             .Select(c => c.CustomerID)
                                             .ToHashSet();

            var orders = OrdersCSV
                .GroupBy(o => o.OrderID)
                .Select(g => g.First())
                .Where(o => existingCustomerIds.Contains(o.CustomerID)) 
                .Select(o => new Orders
                {
                    CustomerID = o.CustomerID,
                    OrderDate = o.OrderDate,
                    Status = o.Status,
                    DataSource = sourceOrders,   // guarda la FK si existe
                }).ToList();

            context.Orders.AddRange(orders);
            context.SaveChanges();

            // Diccionario de OrderIDs existentes para validar FK
            var sourceOrdersDetails = context.DataSources.FirstOrDefault(ds => ds.SourceID == 4);

            var existingOrderIds = context.Orders.Select(o => o.OrderID).ToHashSet();

            var orderDetails = OrderDetailsCSV
                .GroupBy(od => new { od.OrderID, od.ProductID })
                .Select(g => g.First())
                .Select(od => new order_details
                {
                    OrderID = od.OrderID,
                    ProductID = od.ProductID,
                    Quantity = od.Quantity,
                    TotalPrice = od.TotalPrice,
                    DataSource = sourceOrdersDetails  // FK si existe
                }).ToList();
            context.OrderDetails.AddRange(orderDetails);
            context.SaveChanges();
        }
        Console.WriteLine("=== Pipeline ETL Finalizado ===");
    }
}
