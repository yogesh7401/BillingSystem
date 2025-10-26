using System;
using System.Collections.Generic;
using System.IO;

namespace BillingSystem
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public double Price { get; set; }
    }

    public static class ProductMaster
    {
        private const string ProductFile = "Products.csv";

        public static List<Product> GetProducts()
        {
            var products = new List<Product>();

            if (!File.Exists(ProductFile))
            {
                Console.WriteLine($"'{ProductFile}' not found. Please create the file in project folder.");
                return products;
            }

            var lines = File.ReadAllLines(ProductFile);
            for (int i = 1; i < lines.Length; i++)
            {
                var parts = lines[i].Split(',');

                if (parts.Length == 3 &&
                    int.TryParse(parts[0], out int id) &&
                    double.TryParse(parts[2], out double price))
                {
                    products.Add(new Product
                    {
                        Id = id,
                        Name = parts[1],
                        Price = price
                    });
                }
            }

            return products;
        }
    }
}
