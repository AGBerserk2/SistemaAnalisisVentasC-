using CsvHelper;
using CsvHelper.Configuration;
using Persistence.Entities;
using Persistence.dto;
using System.Globalization;
using Persistance.Entity;

namespace Persistance.Services
{
    public class CsvService
    {
        // ---- Customers ----
        public CsvService()
        {
            
        }
        public List<Customers> LeerCustomers(string filePath)
        {
            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = ",",
                HeaderValidated = null,
                MissingFieldFound = null
            });

            return csv.GetRecords<Customers>().ToList();
        }
        public List<ProductCsv> FiltrarCategories(string filePath)
        {
            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = ",",
                HeaderValidated = null,
                MissingFieldFound = null
            });

            return csv.GetRecords<ProductCsv>().ToList();
        }

        // ---- Products ----
        public List<Product> LeerProducts(string filePath)
        {
            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = ",",
                HeaderValidated = null,
                MissingFieldFound = null
            });

            return csv.GetRecords<Product>().ToList();
        }

        // ---- Orders ----
        public List<Orders> LeerOrders(string filePath)
        {
            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = ",",
                HeaderValidated = null,
                MissingFieldFound = null
            });

            return csv.GetRecords<Orders>().ToList();
        }

        // ---- OrderDetails ----
        public List<order_details> LeerOrderDetails(string filePath)
        {
            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = ",",
                HeaderValidated = null,
                MissingFieldFound = null
            });

            return csv.GetRecords<order_details>().ToList();
        }
    }
}
