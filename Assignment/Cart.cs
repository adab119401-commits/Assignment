using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    internal class Cart
    {
        private List<CartItem> items;
        public Cart()

        {
            items = new List<CartItem>();
        }

        public void AddItem(string itemName, decimal price, int quantity)
        {
            CartItem newItem = new CartItem(itemName, price, quantity);
            items.Add(newItem);
            Console.WriteLine($"\nAdded {quantity}  {itemName} to your cart");
        }
        public void DisplayCartItems()
        {
            if (items.Count == 0)
            {
                Console.WriteLine("\nYour cart is empty.");
                return;
            }
            Console.WriteLine("\n----------Your Cart ----------");
            foreach (CartItem item in items)
            {
                Console.WriteLine($"{item.ItemName}: {item.Quantity} x ${item.Price} = ${item.Price * item.Quantity}");
            }
        }

        public void RemoveItem(string itemName)
        {
            CartItem? itemToRemove = null;

            foreach (CartItem item in items)
            {
                if (item.ItemName.ToUpper() == itemName.ToUpper())
                {
                    itemToRemove = item;
                    break;
                }
            }

                if (itemToRemove != null)
                {
                    items.Remove(itemToRemove);
                    Console.WriteLine($"\nRemoved {itemToRemove.ItemName} from your cart");
                }
            
            else
                {
                    Console.WriteLine($"\nItem '{itemName}' not found in your cart.");
                }
            
        }

        public decimal CalculateTotal()
        {
            decimal total = 0;
            foreach (CartItem item in items)
            {
                total += item.Price * item.Quantity;
            }
            return total;
        }
    }
}

