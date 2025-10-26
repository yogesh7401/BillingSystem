using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BillingSystem
{
    public static class CreateBill
    {
        public static void Start()
        {
            var products = ProductMaster.GetProducts();
            if (products.Count == 0)
            {
                Console.WriteLine("No products available. Please check Products.csv.");
                return;
            }

            var purchasedItems = new List<(string name, int qty, double price)>();
            double subtotal = 0;

            Console.WriteLine("\nAvailable Products:");
            foreach (var p in products)
                Console.WriteLine($"{p.Id} - {p.Name,-12} Rs. {p.Price}");

            while (true)
            {
                Console.Write("\nEnter product number (0 to finish): ");
                if (!int.TryParse(Console.ReadLine(), out int choice) || choice == 0)
                    break;

                var selected = products.FirstOrDefault(p => p.Id == choice);
                if (selected == null)
                {
                    Console.WriteLine("Invalid product ID. Try again.");
                    continue;
                }

                Console.Write("Enter quantity: ");
                if (!int.TryParse(Console.ReadLine(), out int qty) || qty <= 0)
                {
                    Console.WriteLine("Invalid quantity. Try again.");
                    continue;
                }

                double lineTotal = selected.Price * qty;
                purchasedItems.Add((selected.Name, qty, lineTotal));
                subtotal += lineTotal;

                Console.WriteLine($"Added {selected.Name} x{qty} = Rs. {lineTotal}");
            }

            if (purchasedItems.Count == 0)
            {
                Console.WriteLine("No items purchased. Returning to menu...");
                return;
            }

            double tax = subtotal * 0.05;
            double total = subtotal + tax;

            Console.WriteLine($"\nSubtotal: Rs. {subtotal}");
            Console.WriteLine($"GST (5%): Rs. {tax}");
            Console.WriteLine($"Total: Rs. {total}");

            SaveBill(purchasedItems, subtotal, tax, total);
        }

        private static void SaveBill(List<(string name, int qty, double price)> items, double subtotal, double tax, double total)
        {
            string folder = "Bills";
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string fileName = $"Bill_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
            string filePath = Path.Combine(folder, fileName);

            using (StreamWriter sw = new StreamWriter(filePath))
            {
                sw.WriteLine("==========================");
                sw.WriteLine("        BILL RECEIPT      ");
                sw.WriteLine("==========================");
                sw.WriteLine($"Date: {DateTime.Now}");
                sw.WriteLine();

                foreach (var item in items)
                    sw.WriteLine($"{item.name,-15} x{item.qty} = Rs. {item.price}");

                sw.WriteLine("\n--------------------------");
                sw.WriteLine($"Subtotal: Rs. {subtotal}");
                sw.WriteLine($"GST (5%): Rs. {tax}");
                sw.WriteLine($"Total: Rs. {total}");
                sw.WriteLine("==========================");
            }

            Console.WriteLine($"\n✅ Bill saved successfully → {filePath}\n");
        }
    }
}
