using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace HelloWorld
{
    // Note: class name changed to PascalCase to follow .NET naming conventions.
    public class StoreManager
    {
        private static readonly List<Product> Products = new List<Product>
        {
            new Product(1, "rice", 500),
            new Product(2, "beans", 100),
            new Product(3, "yam", 300),
            new Product(4, "palm oil", 1200),
            new Product(5, "fishes", 3000),
            new Product(6, "fresh tomatoes", 4500),
            new Product(7, "biscuits", 3013),
            new Product(8, "smoked fish", 2000),
            new Product(9, "maggi", 1500)
        };

        private static readonly List<CartItem> Cart = new List<CartItem>();

        public static void Main()
        {
            Console.WriteLine("Welcome to our store");
            Console.WriteLine(new string('-', 30));
            Console.WriteLine("Type 'view' to see your cart, 'remove' to delete an item, 'checkout' to finish.");
            Console.WriteLine();

            while (true)
            {
                ListItems();
                var product = PromptForProduct();
                if (product == null)
                {
                    // command (view/remove/checkout) handled inside PromptForProduct
                    continue;
                }

                int quantity = PromptForQuantity(product);
                AddToCart(product, quantity);

                Console.WriteLine();
                Console.Write("Do you want to buy another item? (yes/no): ");
                var response = Console.ReadLine()?.Trim().ToLowerInvariant();
                while (response != "yes" && response != "no")
                {
                    Console.Write("Please answer 'yes' or 'no': ");
                    response = Console.ReadLine()?.Trim().ToLowerInvariant();
                }

                if (response == "no")
                    break;
            }

            CheckOut();
        }

        private static void ListItems()
        {
            Console.WriteLine();
            Console.WriteLine("Items available:");
            foreach (var p in Products)
            {
                Console.WriteLine($"{p.Id}. {p.Name} : {FormatCurrency(p.Price)}");
            }
            Console.WriteLine();
        }

        private static Product? PromptForProduct()
        {
            while (true)
            {
                Console.Write("Enter item number to buy (or 'view', 'remove', 'checkout'): ");
                var input = Console.ReadLine()?.Trim().ToLowerInvariant();

                if (string.IsNullOrEmpty(input))
                {
                    Console.WriteLine("Input cannot be empty. Try again.");
                    continue;
                }

                if (input == "view")
                {
                    DisplayCart();
                    return null;
                }

                if (input == "remove")
                {
                    HandleRemove();
                    return null;
                }

                if (input == "checkout")
                {
                    CheckOut();
                    Environment.Exit(0);
                }

                if (int.TryParse(input, out int id))
                {
                    var product = Products.FirstOrDefault(p => p.Id == id);
                    if (product != null)
                        return product;

                    Console.WriteLine("No product with that number. Please choose a valid item.");
                }
                else
                {
                    Console.WriteLine("Invalid input. Enter a number or a command.");
                }
            }
        }

        private static int PromptForQuantity(Product product)
        {
            while (true)
            {
                Console.Write($"Choose quantity of {product.Name} to buy: ");
                var q = Console.ReadLine()?.Trim();
                if (int.TryParse(q, out int quantity) && quantity > 0)
                {
                    return quantity;
                }

                Console.WriteLine("Please enter a positive whole number for quantity.");
            }
        }

        private static void AddToCart(Product product, int quantity)
        {
            var existing = Cart.FirstOrDefault(ci => ci.Product.Id == product.Id);
            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                Cart.Add(new CartItem(product, quantity));
            }

            Console.WriteLine($"{quantity} × {product.Name} added to cart. Subtotal: {FormatCurrency(product.Price * quantity)}");
        }

        private static void DisplayCart()
        {
            Console.WriteLine();
            if (Cart.Count == 0)
            {
                Console.WriteLine("Your cart is empty.");
                return;
            }

            Console.WriteLine("Your cart:");
            int grandTotal = 0;
            for (int i = 0; i < Cart.Count; i++)
            {
                var ci = Cart[i];
                int total = ci.Product.Price * ci.Quantity;
                grandTotal += total;
                Console.WriteLine($"{i + 1}. {ci.Product.Name} × {ci.Quantity} = {FormatCurrency(total)}");
            }

            Console.WriteLine($"Grand total: {FormatCurrency(grandTotal)}");
            Console.WriteLine();
        }

        private static void HandleRemove()
        {
            if (Cart.Count == 0)
            {
                Console.WriteLine("Cart is empty. Nothing to remove.");
                return;
            }

            DisplayCart();
            Console.Write("Enter the cart item number to remove (or 'cancel'): ");
            var input = Console.ReadLine()?.Trim().ToLowerInvariant();
            if (input == "cancel" || string.IsNullOrEmpty(input)) return;

            if (int.TryParse(input, out int index) && index >= 1 && index <= Cart.Count)
            {
                var removed = Cart[index - 1];
                Cart.RemoveAt(index - 1);
                Console.WriteLine($"Removed {removed.Product.Name} from cart.");
            }
            else
            {
                Console.WriteLine("Invalid selection. No item removed.");
            }
        }

        private static void CheckOut()
        {
            Console.WriteLine();
            Console.WriteLine("Checkout:");
            if (Cart.Count == 0)
            {
                Console.WriteLine("Your cart is empty. Nothing to checkout.");
                return;
            }

            int grandTotal = Cart.Sum(ci => ci.Product.Price * ci.Quantity);
            DisplayCart();
            Console.WriteLine($"Please pay: {FormatCurrency(grandTotal)}");
            Console.WriteLine("Thank you for shopping with us!");
        }

        private static string FormatCurrency(int amount)
        {
            // Format as Naira with thousands separators, e.g. ₦1,500
            return $"₦{amount:N0}";
        }

        // Simple product model
        private record Product(int Id, string Name, int Price);

        // Cart item model
        private class CartItem
        {
            public Product Product { get; }
            public int Quantity { get; set; }

            public CartItem(Product product, int quantity)
            {
                Product = product;
                Quantity = quantity;
            }
        }
    }
}
