using System;

namespace BillingSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("==========================");
                Console.WriteLine("      BILLING SYSTEM      ");
                Console.WriteLine("==========================");
                Console.WriteLine("1. Create New Bill");
                Console.WriteLine("2. View Bills");
                Console.WriteLine("3. Exit");
                Console.Write("Enter choice: ");

                string? choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        CreateBill.Start();
                        break;
                    case "2":
                        ViewBills.Show();
                        break;
                    case "3":
                        Console.WriteLine("Exiting... Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid choice, try again.");
                        break;
                }
            }
        }
    }
}
