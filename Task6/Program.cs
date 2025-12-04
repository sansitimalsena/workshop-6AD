using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        // Sample list of bookings
        List<Booking> bookings = new List<Booking>
        {
            new Booking { CustomerName = "Ram", Destination = "Pokhara", Price = 8000, DurationInDay = 3, IsInternational = false },
            new Booking { CustomerName = "Sita", Destination = "Bangkok", Price = 25000, DurationInDay = 5, IsInternational = true },
            new Booking { CustomerName = "John", Destination = "Kathmandu", Price = 12000, DurationInDay = 2, IsInternational = false },
            new Booking { CustomerName = "Asha", Destination = "Singapore", Price = 40000, DurationInDay = 7, IsInternational = true }
        };

        // LINQ filtering:
        var filteredTours = bookings
            .Where(b => b.Price > 10000 && b.DurationInDay > 4)
            .ToList();

        Console.WriteLine("Filtered Tours (Price > 10,000 AND Duration > 4 days):\n");

        foreach (var b in filteredTours)
        {
            Console.WriteLine($"Customer: {b.CustomerName}, Destination: {b.Destination}, Price: {b.Price}, Duration: {b.DurationInDay} days");
        }
    }
}
