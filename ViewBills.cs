using System;
using System.IO;

namespace BillingSystem
{
    public static class ViewBills
    {
        public static void Show()
        {
            string folder = "Bills";

            if (!Directory.Exists(folder))
            {
                Console.WriteLine("No bills found yet.");
                return;
            }

            var files = Directory.GetFiles(folder, "*.txt");
            if (files.Length == 0)
            {
                Console.WriteLine("No bills to display.");
                return;
            }

            Console.WriteLine("\nSaved Bills:");
            for (int i = 0; i < files.Length; i++)
                Console.WriteLine($"{i + 1}. {Path.GetFileName(files[i])}");

            Console.Write("\nEnter bill number to view: ");
            if (int.TryParse(Console.ReadLine(), out int choice) && choice > 0 && choice <= files.Length)
            {
                Console.WriteLine(File.ReadAllText(files[choice - 1]));
            }
            else
            {
                Console.WriteLine("Invalid selection.");
            }
        }
    }
}
