using System;

namespace GrocerySalesSystem;

public static class Program
{
    public static void Main()
    {
        string[] product = { "Pancit Canton", "Coke", "Redhorse", "Eggs" };
        int[] presyo = { 25, 25, 60, 10 };
        int choice, qty;
        double tot = 0, cash, change;

        while (true)
        {
            Console.WriteLine("\nItems:");
            for (int i = 0; i < product.Length; i++)
            {
                Console.WriteLine((i + 1) + ". " + product[i] + " - " + presyo[i] + " Pesos");
            }

            Console.WriteLine("5. Proceed to Payment");
            Console.Write("Select item (1-5): ");
            choice = Convert.ToInt16(Console.ReadLine());

            if (choice == 5) { 
            break;
        }
            Console.Write("Enter quantity: ");
            qty = Convert.ToInt16(Console.ReadLine());

            tot += presyo[choice - 1] * qty;

            Console.WriteLine("\nAdd " + product[choice - 1]);
        }

        Console.WriteLine("\n=================");
        Console.WriteLine("Total Amount: " + tot);
        Console.Write("Enter cash: ");
        cash = Convert.ToDouble(Console.ReadLine());

        change = cash - tot;

        Console.WriteLine("Change: " + change);
        Console.WriteLine("=================");
        Console.WriteLine("Thank you!");
    }
}
