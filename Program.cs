using System;

class Program
{
    static void Main()
    {
        // Ask the user for their age
        Console.Write("Enter your age: ");
        int age = Convert.ToInt32(Console.ReadLine());

        double ticketPrice;

        // Check if senior (65+) or child (12 and below)
        if (age >= 65 || age <= 12)
        {
            ticketPrice = 7.0;
        }
        else
        {
            ticketPrice = 10.0;
        }

        // Display ticket price
        Console.WriteLine($"Your ticket price is: GHC{ticketPrice}");

        // Keep console window open until a key is pressed
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
