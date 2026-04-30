using System;
using System.Collections.Generic;

namespace ShoppingCart
{
    class Product
    {
        public int Id;
        public string Name;
        public double Price;
        public int RemainingStock;
        public string Category;

        public void DisplayProduct()
        {
            Console.WriteLine(Id + ". " + Name + " - ₱" + Price + " | Stock: " + RemainingStock + " | " + Category);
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

    class Order
    {
        public int ReceiptNo;
        public double FinalTotal;
    }

    internal class Program
    {
        static int receiptCounter = 1;
        static List<Order> orderHistory = new List<Order>();

        static void Main(string[] args)
        {
            Product[] products = new Product[]
            {
                new Product{ Id = 1, Name = "Laptop", Price = 30000, RemainingStock = 5, Category="Electronics"},
                new Product{ Id = 2, Name = "Mouse", Price = 500, RemainingStock = 10, Category="Electronics"},
                new Product{ Id = 3, Name = "Keyboard", Price = 1000, RemainingStock = 8, Category="Electronics"},
                new Product{ Id = 4, Name = "Headset", Price = 1500, RemainingStock = 0, Category="Electronics"}
            };

            Product[] cart = new Product[20];
            int[] quantities = new int[20];
            int cartCount = 0;

            string choice;

            do
            {
                Console.WriteLine("\n=== MAIN MENU ===");
                Console.WriteLine("1. Add to Cart");
                Console.WriteLine("2. View Cart");
                Console.WriteLine("3. Remove Item");
                Console.WriteLine("4. Update Quantity");
                Console.WriteLine("5. Clear Cart");
                Console.WriteLine("6. Search Product");
                Console.WriteLine("7. Checkout");
                Console.WriteLine("8. View History");
                Console.WriteLine("0. Exit");

                Console.Write("Choose: ");
                choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddToCart(products, cart, quantities, ref cartCount);
                        break;
                    case "2":
                        ViewCart(cart, quantities, cartCount);
                        break;
                    case "3":
                        RemoveItem(cart, quantities, ref cartCount);
                        break;
                    case "4":
                        UpdateQuantity(cart, quantities, cartCount);
                        break;
                    case "5":
                        cartCount = 0;
                        Console.WriteLine("Cart cleared.");
                        break;
                    case "6":
                        SearchProduct(products);
                        break;
                    case "7":
                        Checkout(products, cart, quantities, ref cartCount);
                        break;
                    case "8":
                        ViewHistory();
                        break;
                }

            } while (choice != "0");

            Console.WriteLine("Thank you!");
        }

        // ================= ADD TO CART =================
        static void AddToCart(Product[] products, Product[] cart, int[] qty, ref int count)
        {
            Console.WriteLine("\nPRODUCTS:");
            foreach (var p in products) p.DisplayProduct();

            Console.Write("Enter product ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) return;

            Product selected = null;

            foreach (var p in products)
            {
                if (p.Id == id)
                {
                    selected = p;
                    break;
                }
            }

            if (selected == null)
            {
                Console.WriteLine("Invalid product.");
                return;
            }

            Console.Write("Quantity: ");
            if (!int.TryParse(Console.ReadLine(), out int q)) return;

            if (!selected.HasEnoughStock(q))
            {
                Console.WriteLine("Not enough stock.");
                return;
            }

            cart[count] = selected;
            qty[count] = q;
            count++;

            selected.DeductStock(q);
            Console.WriteLine("Added to cart!");
        }

        // ================= VIEW CART =================
        static void ViewCart(Product[] cart, int[] qty, int count)
        {
            Console.WriteLine("\nCART:");
            if (count == 0)
            {
                Console.WriteLine("Empty cart.");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine((i + 1) + ". " + cart[i].Name + " x" + qty[i]);
            }
        }

        // ================= REMOVE =================
        static void RemoveItem(Product[] cart, int[] qty, ref int count)
        {
            Console.Write("Item #: ");
            if (!int.TryParse(Console.ReadLine(), out int i)) return;
            i--;

            if (i < 0 || i >= count) return;

            for (int j = i; j < count - 1; j++)
            {
                cart[j] = cart[j + 1];
                qty[j] = qty[j + 1];
            }
            count--;

            Console.WriteLine("Removed.");
        }

        // ================= UPDATE =================
        static void UpdateQuantity(Product[] cart, int[] qty, int count)
        {
            Console.Write("Item #: ");
            if (!int.TryParse(Console.ReadLine(), out int i)) return;
            i--;

            if (i < 0 || i >= count) return;

            Console.Write("New qty: ");
            if (!int.TryParse(Console.ReadLine(), out int q)) return;

            qty[i] = q;
        }

        // ================= SEARCH =================
        static void SearchProduct(Product[] products)
        {
            Console.Write("Search: ");
            string s = Console.ReadLine().ToLower();

            foreach (var p in products)
            {
                if (p.Name.ToLower().Contains(s))
                    p.DisplayProduct();
            }
        }

        // ================= CHECKOUT =================
        static void Checkout(Product[] products, Product[] cart, int[] qty, ref int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Cart empty.");
                return;
            }

            double total = 0;

            Console.WriteLine("\n=== RECEIPT ===");

            for (int i = 0; i < count; i++)
            {
                double sub = cart[i].GetItemTotal(qty[i]);
                total += sub;
                Console.WriteLine(cart[i].Name + " x" + qty[i] + " = ₱" + sub);
            }

            double discount = total >= 5000 ? total * 0.10 : 0;
            double finalTotal = total - discount;

            double payment;

            while (true)
            {
                Console.Write("Payment: ");
                if (double.TryParse(Console.ReadLine(), out payment) && payment >= finalTotal)
                    break;

                Console.WriteLine("Invalid / insufficient payment.");
            }

            double change = payment - finalTotal;

            Console.WriteLine("\nReceipt No: " + receiptCounter);
            Console.WriteLine("Date: " + DateTime.Now);
            Console.WriteLine("Total: ₱" + finalTotal);
            Console.WriteLine("Payment: ₱" + payment);
            Console.WriteLine("Change: ₱" + change);

            orderHistory.Add(new Order
            {
                ReceiptNo = receiptCounter,
                FinalTotal = finalTotal
            });

            receiptCounter++;

            Console.WriteLine("\nLOW STOCK ALERT:");
            foreach (var p in products)
            {
                if (p.RemainingStock <= 5)
                    Console.WriteLine(p.Name + " low stock!");
            }

            count = 0;
        }

        // ================= HISTORY =================
        static void ViewHistory()
        {
            Console.WriteLine("\nORDER HISTORY:");
            if (orderHistory.Count == 0)
            {
                Console.WriteLine("No orders yet.");
                return;
            }

            foreach (var o in orderHistory)
            {
                Console.WriteLine("Receipt #" + o.ReceiptNo + " - ₱" + o.FinalTotal);
            }
        }
    }
}
