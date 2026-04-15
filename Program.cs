using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ShoppingCart
{
    class Product
    {
        public int Id;
        public string Name;
        public double Price;
        public int RemainingStock;

        public void DisplayProduct()
        {
            Console.WriteLine(Id + ". " + Name + " - ₱" + Price + " | Stock: " + RemainingStock);
        }

        public double GetItemTotal(int quantity)
        {
            return Price * quantity;
        }

        public bool HasEnoughStock(int quantity)
        {
            return RemainingStock >= quantity;
        }

        public void DeductStock(int quantity)
        {
            RemainingStock -= quantity;
        }
    }



    internal class Program
    {
        static void Main(string[] args)
        {
            Product[] products = new Product[]
            {
                new Product{ Id = 1, Name = "Laptop", Price = 30000, RemainingStock = 5 },
                new Product{ Id = 2, Name = "Mouse", Price = 500, RemainingStock = 10 },
                new Product{ Id = 3, Name = "Keyboard", Price = 1000, RemainingStock = 8 },
                new Product{ Id = 4, Name = "Headset", Price = 1500, RemainingStock = 0 }
            };

            Product[] cart = new Product[10];
            int[] quantities = new int[10];
            int cartCount = 0;

            string choice = "Y"; // ✅ FIXED (initialized)

            do
            {
                Console.WriteLine("\n=== STORE MENU ===");
                foreach (var p in products)
                {
                    p.DisplayProduct();
                }

                Console.Write("Enter product number: ");
                if (!int.TryParse(Console.ReadLine(), out int productNumber) || productNumber < 1 || productNumber > products.Length)
                {
                    Console.WriteLine("Invalid product number.");
                    continue;
                }

                Product selected = products[productNumber - 1];

                if (selected.RemainingStock == 0)
                {
                    Console.WriteLine("Product is out of stock.");
                    continue;
                }

                Console.Write("Enter quantity: ");
                if (!int.TryParse(Console.ReadLine(), out int qty) || qty <= 0)
                {
                    Console.WriteLine("Invalid quantity.");
                    continue;
                }

                if (!selected.HasEnoughStock(qty))
                {
                    Console.WriteLine("Not enough stock available.");
                    continue;
                }

                // Check duplicate
                bool found = false;
                for (int i = 0; i < cartCount; i++)
                {
                    if (cart[i].Id == selected.Id)
                    {
                        quantities[i] += qty;
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    if (cartCount >= cart.Length)
                    {
                        Console.WriteLine("Cart is full.");
                        continue;
                    }

                    cart[cartCount] = selected;
                    quantities[cartCount] = qty;
                    cartCount++;
                }

                selected.DeductStock(qty);
                Console.WriteLine("Added to cart!");

                Console.Write("Add more? (Y/N): ");
                choice = Console.ReadLine()?.ToUpper();

            } while (choice == "Y");

            // Receipt
            double grandTotal = 0;
            Console.WriteLine("\n=== RECEIPT ===");

            for (int i = 0; i < cartCount; i++)
            {
                double subtotal = cart[i].GetItemTotal(quantities[i]);
                grandTotal += subtotal;

                Console.WriteLine(cart[i].Name + " x" + quantities[i] + " = ₱" + subtotal);
            }

            Console.WriteLine("Grand Total: ₱" + grandTotal);

            double discount = 0;
            if (grandTotal >= 5000)
            {
                discount = grandTotal * 0.10;
                Console.WriteLine("Discount (10%): ₱" + discount);
            }

            double finalTotal = grandTotal - discount;
            Console.WriteLine("Final Total: ₱" + finalTotal);

            Console.WriteLine("\n=== UPDATED STOCK ===");
            foreach (var p in products)
            {
                Console.WriteLine(p.Name + " - Remaining: " + p.RemainingStock);
            }

            Console.WriteLine("\nThank you for shopping!");
        }
    }
}

