// See https://aka.ms/new-console-template for more information
using Assignment;

Console.WriteLine("Hello, Welcome to M's GROCERY STORE!");
Console.WriteLine("We are ultimately delighted to have you here");
Console.WriteLine("Please follow the instructions to select your choice of item");
Console.WriteLine("Happy Shopping!");
Console.WriteLine();


List<string> itemName = new List<string> { "Rice", "Beans", "Bread", "Milk", "Sugar" };
List<decimal> price = new List<decimal> { 85m, 70m, 18m, 35m, 22m };

Cart cart = new Cart();
CartItem.DisplayItems(itemName, price);

bool shopping = true;

while (shopping)
{
    Console.WriteLine("\nWhat would you like to do?");
    Console.WriteLine("1. Add items to cart");
    Console.WriteLine("2. view cart");
    Console.WriteLine("3. Remove item from cart");
    Console.WriteLine("4. Get total bill");
    Console.WriteLine("5. Checkout");
    Console.WriteLine("Enter your choice in digit (1-4): ");
    string choice = Console.ReadLine() ?? "";


    switch (choice)
    {
        case "1":
            Console.WriteLine("\nEnter item number to add: ");
            int itemNumber = int.Parse(Console.ReadLine()!);
            Console.WriteLine("Enter quantity: ");
            int quantity = int.Parse(Console.ReadLine()!);

            int index = itemNumber - 1;
            cart.AddItem(itemName[index], price[index], quantity);
            break;

        case "2":
            cart.DisplayCartItems();
            break;

        case "3":
            Console.WriteLine("\nEnter the name of the item(s) to remove: ");
            string itemToRemove = Console.ReadLine() ?? "";
            cart.RemoveItem(itemToRemove);
            break;

        case "4":
            decimal total = cart.CalculateTotal();
            Console.WriteLine($"Your bill is: ${total}");
            break;

        case "5":
            shopping = false;
            break;

        default:
            Console.WriteLine("Invalid choice. Please try again.");
            break;
    
    }

}

   