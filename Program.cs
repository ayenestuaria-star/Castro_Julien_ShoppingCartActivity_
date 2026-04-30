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
                new Product{ Id = 4, Name = "Shirt", Price = 700, RemainingStock = 15, Category="Clothing"},
                new Product{ Id = 5, Name = "Burger", Price = 120, RemainingStock = 20, Category="Food"}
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
                Console.WriteLine("7. Filter by Category");
                Console.WriteLine("8. View Order History");
                Console.WriteLine("9. Checkout");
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
                        FilterCategory(products);
                        break;

                    case "8":
                        ViewHistory();
                        break;

                    case "9":
                        Checkout(products, cart, quantities, ref cartCount);
                        break;
                }

            } while (choice != "0");

            Console.WriteLine("Thank you!");
        }

        static void AddToCart(Product[] products, Product[] cart, int[] quantities, ref int cartCount)
        {
            Console.WriteLine("\n=== PRODUCTS ===");
            foreach (var p in products) p.DisplayProduct();

            Console.Write("Enter product number: ");
            if (!int.TryParse(Console.ReadLine(), out int num) || num < 1 || num > products.Length)
            {
                Console.WriteLine("Invalid.");
                return;
            }

            Product selected = products[num - 1];

            Console.Write("Enter quantity: ");
            if (!int.TryParse(Console.ReadLine(), out int qty) || qty <= 0)
            {
                Console.WriteLine("Invalid.");
                return;
            }

            if (!selected.HasEnoughStock(qty))
            {
                Console.WriteLine("Not enough stock.");
                return;
            }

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
                cart[cartCount] = selected;
                quantities[cartCount] = qty;
                cartCount++;
            }

            selected.DeductStock(qty);
            Console.WriteLine("Added!");
        }

        static void ViewCart(Product[] cart, int[] quantities, int count)
        {
            Console.WriteLine("\n=== CART ===");
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine((i + 1) + ". " + cart[i].Name + " x" + quantities[i]);
            }
        }

        static void RemoveItem(Product[] cart, int[] quantities, ref int count)
        {
            Console.Write("Enter item #: ");
            int index = int.Parse(Console.ReadLine()) - 1;

            if (index >= 0 && index < count)
            {
                for (int i = index; i < count - 1; i++)
                {
                    cart[i] = cart[i + 1];
                    quantities[i] = quantities[i + 1];
                }
                count--;
                Console.WriteLine("Removed.");
            }
        }

        static void UpdateQuantity(Product[] cart, int[] quantities, int count)
        {
            Console.Write("Enter item #: ");
            int index = int.Parse(Console.ReadLine()) - 1;

            if (index >= 0 && index < count)
            {
                Console.Write("New qty: ");
                int newQty = int.Parse(Console.ReadLine());
                quantities[index] = newQty;
            }
        }

        static void SearchProduct(Product[] products)
        {
            Console.Write("Search: ");
            string input = Console.ReadLine().ToLower();

            foreach (var p in products)
            {
                if (p.Name.ToLower().Contains(input))
                {
                    p.DisplayProduct();
                }
            }
        }

        static void FilterCategory(Product[] products)
        {
            Console.WriteLine("1. Food\n2. Electronics\n3. Clothing");
            Console.Write("Choose: ");
            string cat = Console.ReadLine();

            string selected = cat == "1" ? "Food" :
                              cat == "2" ? "Electronics" : "Clothing";

            foreach (var p in products)
            {
                if (p.Category == selected)
                {
                    p.DisplayProduct();
                }
            }
        }

        static void Checkout(Product[] products, Product[] cart, int[] quantities, ref int count)
        {
            double total = 0;

            Console.WriteLine("\n=== RECEIPT ===");

            for (int i = 0; i < count; i++)
            {
                double sub = cart[i].GetItemTotal(quantities[i]);
                total += sub;
                Console.WriteLine(cart[i].Name + " x" + quantities[i] + " = ₱" + sub);
            }

            double discount = total >= 5000 ? total * 0.10 : 0;
            double finalTotal = total - discount;

            Console.WriteLine("Final Total: ₱" + finalTotal);

            double payment;
            while (true)
            {
                Console.Write("Enter payment: ");
                if (double.TryParse(Console.ReadLine(), out payment) && payment >= finalTotal)
                    break;

                Console.WriteLine("Invalid or insufficient payment.");
            }

            double change = payment - finalTotal;

            Console.WriteLine("\nReceipt #: " + receiptCounter);
            Console.WriteLine("Date: " + DateTime.Now);
            Console.WriteLine("Change: ₱" + change);

            orderHistory.Add(new Order { ReceiptNo = receiptCounter, FinalTotal = finalTotal });
            receiptCounter++;

            Console.WriteLine("\nLOW STOCK ALERT:");
            foreach (var p in products)
            {
                if (p.RemainingStock <= 5)
                {
                    Console.WriteLine(p.Name + " low stock!");
                }
            }

            count = 0;
        }

        static void ViewHistory()
        {
            Console.WriteLine("\n=== ORDER HISTORY ===");
            foreach (var o in orderHistory)
            {
                Console.WriteLine("Receipt #" + o.ReceiptNo + " - ₱" + o.FinalTotal);
            }
        }
    }
}

