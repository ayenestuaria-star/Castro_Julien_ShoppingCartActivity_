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
        public DateTime OrderDate;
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
            Console.ReadLine();
        }

        // ================= ADD TO CART =================
        static void AddToCart(Product[] products, Product[] cart, int[] qty, ref int count)
        {
            Console.WriteLine("\nPRODUCTS:");
            foreach (var p in products) p.DisplayProduct();

            Console.Write("Enter product ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid input.");
                return;
            }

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
                Console.WriteLine("Product not found.");
                return;
            }

            Console.Write("Quantity: ");
            if (!int.TryParse(Console.ReadLine(), out int q) || q <= 0)
            {
                Console.WriteLine("Invalid quantity.");
                return;
            }

            if (!selected.HasEnoughStock(q))
            {
                Console.WriteLine("Not enough stock.");
                return;
            }

            if (count >= cart.Length)
            {
                Console.WriteLine("Cart is full.");
                return;
            }

            // Check if product is already in cart
            for (int i = 0; i < count; i++)
            {
                if (cart[i].Id == selected.Id)
                {
                    if (!selected.HasEnoughStock(qty[i] + q))
                    {
                        Console.WriteLine("Not enough stock for additional quantity.");
                        return;
                    }
                    qty[i] += q;
                    Console.WriteLine("Quantity updated in cart!");
                    return;
                }
            }

            cart[count] = selected;
            qty[count] = q;
            count++;
            Console.WriteLine("Added to cart successfully!");
        }

        // ================= VIEW CART =================
        static void ViewCart(Product[] cart, int[] qty, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("\nYour cart is empty.");
                return;
            }

            Console.WriteLine("\n=== YOUR CART ===");
            double total = 0;
            for (int i = 0; i < count; i++)
            {
                double itemTotal = cart[i].GetItemTotal(qty[i]);
                Console.WriteLine($"{i + 1}. {cart[i].Name} - ₱{cart[i].Price} x {qty[i]} = ₱{itemTotal}");
                total += itemTotal;
            }
            Console.WriteLine($"\nTotal Amount: ₱{total}");
        }

        // ================= REMOVE ITEM =================
        static void RemoveItem(Product[] cart, int[] qty, ref int count)
        {
            if (count == 0)
            {
                Console.WriteLine("\nCart is empty.");
                return;
            }

            ViewCart(cart, qty, count);
            Console.Write("Enter item number to remove: ");
            if (!int.TryParse(Console.ReadLine(), out int index) || index < 1 || index > count)
            {
                Console.WriteLine("Invalid item number.");
                return;
            }

            // Shift items to fill the gap
            for (int i = index - 1; i < count - 1; i++)
            {
                cart[i] = cart[i + 1];
                qty[i] = qty[i + 1];
            }
            count--;
            Console.WriteLine("Item removed successfully!");
        }

        // ================= UPDATE QUANTITY =================
        static void UpdateQuantity(Product[] cart, int[] qty, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("\nCart is empty.");
                return;
            }

            ViewCart(cart, qty, count);
            Console.Write("Enter item number to update: ");
            if (!int.TryParse(Console.ReadLine(), out int index) || index < 1 || index > count)
            {
                Console.WriteLine("Invalid item number.");
                return;
            }

            Console.Write("Enter new quantity: ");
            if (!int.TryParse(Console.ReadLine(), out int newQty) || newQty <= 0)
            {
                Console.WriteLine("Invalid quantity.");
                return;
            }

            if (!cart[index - 1].HasEnoughStock(newQty))
            {
                Console.WriteLine("Not enough stock.");
                return;
            }

            qty[index - 1] = newQty;
            Console.WriteLine("Quantity updated successfully!");
        }

        // ================= SEARCH PRODUCT =================
        static void SearchProduct(Product[] products)
        {
            Console.Write("\nEnter product name or category to search: ");
            string keyword = Console.ReadLine().ToLower();

            Console.WriteLine("\nSEARCH RESULTS:");
            bool found = false;
            foreach (var p in products)
            {
                if (p.Name.ToLower().Contains(keyword) || p.Category.ToLower().Contains(keyword))
                {
                    p.DisplayProduct();
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No products found matching your search.");
            }
        }

        // ================= CHECKOUT =================
        static void Checkout(Product[] products, Product[] cart, int[] qty, ref int count)
        {
            if (count == 0)
            {
                Console.WriteLine("\nCart is empty. Nothing to checkout.");
                return;
            }

            double total = 0;
            Console.WriteLine("\n=== RECEIPT ===");
            Console.WriteLine($"Receipt No: {receiptCounter}");
            Console.WriteLine($"Date: {DateTime.Now}");
            Console.WriteLine("------------------------------");

            for (int i = 0; i < count; i++)
            {
                cart[i].DeductStock(qty[i]);
                double itemTotal = cart[i].GetItemTotal(qty[i]);
                Console.WriteLine($"{cart[i].Name} - ₱{cart[i].Price} x {qty[i]} = ₱{itemTotal}");
                total += itemTotal;
            }

            Console.WriteLine("------------------------------");
            Console.WriteLine($"Total: ₱{total}");
            Console.WriteLine("Thank you for your purchase!");

            // Save order to history
            orderHistory.Add(new Order
            {
                ReceiptNo = receiptCounter,
                FinalTotal = total,
                OrderDate = DateTime.Now
            });

            receiptCounter++;
            count = 0; // Clear cart after checkout
        }

        // ================= VIEW HISTORY =================
        static void ViewHistory()
        {
            if (orderHistory.Count == 0)
            {
                Console.WriteLine("\nNo order history yet.");
                return;
            }

            Console.WriteLine("\n=== ORDER HISTORY ===");
            foreach (var order in orderHistory)
            {
                Console.WriteLine($"Receipt No: {order.ReceiptNo} | Date: {order.OrderDate} | Total: ₱{order.FinalTotal}");
            }
        }
    }
}
