using System.Globalization;
using System.IO;
using CsvHelper;
using CsvHelper.Configuration;
using Persistence.Entities;

namespace Persistence.Services
{
    public class CsvService
    {
        public List<Customer> LeerCustomers(string filePath, int sourceId)
        {
            using var reader = new StreamReader(filePath);
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HeaderValidated = null,
                MissingFieldFound = null
            };
            using var csv = new CsvReader(reader, config);

            // Registrar el mapeo personalizado
            csv.Context.RegisterClassMap<CustomerMap>();
            var records = csv.GetRecords<Customer>().ToList();

            // Asignar SourceID y normalizar
            records.ForEach(c =>
            {
                c.FirstName = c.FirstName?.Trim().ToUpper()!;
                c.LastName = c.LastName?.Trim().ToUpper()!;
                c.City = c.City?.Trim().ToUpper()!;
                c.Country = c.Country?.Trim().ToUpper()!;
                c.SourceID = sourceId;
            });

            return records;
        }

        public List<Product> LeerProducts(string filePath, int sourceId)
        {
            using var reader = new StreamReader(filePath);
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HeaderValidated = null,
                MissingFieldFound = null
            };
            using var csv = new CsvReader(reader, config);

            csv.Context.RegisterClassMap<ProductMap>();
            var records = csv.GetRecords<Product>().ToList();

            records.ForEach(p =>
            {
                p.ProductName = p.ProductName.Trim().ToUpper();
                p.Category = p.Category?.Trim().ToUpper()!;
                if (p.Price < 0) p.Price = 0;
                if (p.Stock < 0) p.Stock = 0;
                p.SourceID = sourceId;
            });

            return records;
        }
    }

    // Mapas personalizados para ignorar IDs
    public sealed class CustomerMap : ClassMap<Customer>
    {
        public CustomerMap()
        {
            // Ignorar CustomerID
            Map(m => m.FirstName);
            Map(m => m.LastName);
            Map(m => m.City);
            Map(m => m.Country);
            Map(m => m.SourceID);
        }
    }

    public sealed class ProductMap : ClassMap<Product>
    {
        public ProductMap()
        {
            // Ignorar ProductID
            Map(m => m.ProductName);
            Map(m => m.Category);
            Map(m => m.Price);
            Map(m => m.Stock);
            Map(m => m.SourceID);
        }
    }
}
