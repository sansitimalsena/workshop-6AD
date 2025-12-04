using System;
using System.Collections.Generic;
using System.Linq;

public class CashierSales
{
    public string CashierName { get; set; }
    public int DailySales { get; set; }
}

public class Applicant
{
    public string Name { get; set; }
    public int Age { get; set; }
}

public class Song
{
    public string Title { get; set; }
    public int DurationInSeconds { get; set; }
}

public static class LinqExamples
{
    // 1. Aggregation Operators
    public static void RunAggregation()
    {
        var sales = new List<CashierSales>
        {
            new CashierSales { CashierName = "Asha", DailySales = 5000 },
            new CashierSales { CashierName = "Mina", DailySales = 7000 },
            new CashierSales { CashierName = "Raju", DailySales = 3000 }
        };

        int totalCashiers = sales.Count();
        int totalSales = sales.Sum(s => s.DailySales);
        int highestSales = sales.Max(s => s.DailySales);
        int lowestSales = sales.Min(s => s.DailySales);
        double avgSales = sales.Average(s => s.DailySales);

        Console.WriteLine("---- Aggregation Results ----");
        Console.WriteLine($"Total Cashiers: {totalCashiers}");
        Console.WriteLine($"Total Sales: {totalSales}");
        Console.WriteLine($"Highest Sales: {highestSales}");
        Console.WriteLine($"Lowest Sales: {lowestSales}");
        Console.WriteLine($"Average Sales: {avgSales}");
    }

    // 2. Quantifier Operators
    public static void RunQuantifiers()
    {
        var applicants = new List<Applicant>
        {
            new Applicant { Name = "Rita", Age = 17 },
            new Applicant { Name = "Milan", Age = 20 },
            new Applicant { Name = "Sujan", Age = 19 }
        };

        bool anyUnder18 = applicants.Any(a => a.Age < 18);
        bool allAbove16 = applicants.All(a => a.Age > 16);

        Console.WriteLine("\n---- Quantifier Operators ----");
        Console.WriteLine($"Any applicant under 18? {anyUnder18}");
        Console.WriteLine($"All applicants above 16? {allAbove16}");
    }

    // 3. Element Operators
    public static void RunElementOperators()
    {
        var songs = new List<Song>
        {
            new Song { Title = "Hello", DurationInSeconds = 160 },
            new Song { Title = "Mountain", DurationInSeconds = 300 },
            new Song { Title = "Sky High", DurationInSeconds = 700 },
            new Song { Title = "Ocean", DurationInSeconds = 900 }
        };

        var firstSong = songs.First();
        var lastSong = songs.Last();
        var firstAbove4Min = songs.First(s => s.DurationInSeconds > 240);
        var safeSong = songs.FirstOrDefault(s => s.DurationInSeconds > 600);

        Console.WriteLine("\n---- Element Operators ----");
        Console.WriteLine($"First Song: {firstSong.Title}");
        Console.WriteLine($"Last Song: {lastSong.Title}");
        Console.WriteLine($"First song > 4 minutes: {firstAbove4Min.Title}");
        Console.WriteLine("First song > 10 minutes (safe): " +
                          (safeSong != null ? safeSong.Title : "No song found"));
    }
}
