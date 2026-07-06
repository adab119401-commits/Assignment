using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    internal class CartItem
    {
        public string ItemName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public CartItem(string itemName, decimal price, int quantity)
        {
            ItemName = itemName;
            Price = price;
            Quantity = quantity;
        }


        public static void DisplayItems(List<string> itemName, List<decimal> price)
        {
            Console.WriteLine("------------------- AVAILABLE ITEMS -------------------");
            for (int i = 0; i < itemName.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {itemName[i]} - ${price[i]}");
            }
        }
    }
}
