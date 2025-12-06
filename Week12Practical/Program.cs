using System;
using System.Collections.Generic;
using System.IO;

namespace BadShoppingCart
{
    // VIOLATION: SRP (Does too much), DIP (Hard dependencies), OCP (Hard to extend)
    public class ShoppingCart
    {
        public List<string> Items { get; set; } = new List<string>();
        public double TotalAmount { get; set; }

        public void AddItem(string item, double price)
        {
            Items.Add(item);
            TotalAmount += price;
        }

        // VIOLATION: SRP - Checkout handles logic, payment, email, AND logging.
        public void Checkout(string paymentType)
        {
            // 1. Payment Logic (VIOLATION: OCP - Modifying this for new payments risks breaking old ones)
            if (paymentType == "CreditCard")
            {
                Console.WriteLine("Processing Credit Card...");
                // Charge card logic...
            }
            else if (paymentType == "Paypal")
            {
                Console.WriteLine("Redirecting to Paypal...");
            }
            else
            {
                throw new Exception("Payment method not supported.");
            }

            // 2. Logging (VIOLATION: DIP - Hard dependency on File System)
            File.AppendAllText("log.txt", $"Order finished at {DateTime.Now}\n");

            // 3. Email (VIOLATION: DIP - Hard dependency on SmtpClient)
            // We can't test this method without actually sending an email!
            Console.WriteLine("Sending receipt email to user...");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ShoppingCart cart = new ShoppingCart();
            cart.AddItem("Laptop", 1000);
            cart.Checkout("CreditCard");
        }
    }
}