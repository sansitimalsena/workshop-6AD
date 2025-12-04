using System;
using System.Collections.Generic;
using System.Linq;

namespace YourProject
{
    // ----- MODELS -----
    public class Book
    {
        public string Title { get; set; }
        public int Price { get; set; }
    }

    public class Student
    {
        public string Name { get; set; }
    }


    // ----- LINQ EXAMPLES -----
    public static class LinqExamples
    {
        // 1. Selecting / Projection
        public static void RunSelecting()
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

            var squared = numbers.Select(n => n * n).ToList();

            Console.WriteLine("Squared Numbers:");
            squared.ForEach(x => Console.WriteLine(x));
        }


        // 2. Filtering (Where)
        public static void RunFiltering()
        {
            var books = new List<Book>
            {
                new Book { Title = "C# Basics", Price = 800 },
                new Book { Title = "Advanced C#", Price = 1500 },
                new Book { Title = "LINQ Mastery", Price = 1200 }
            };

            var premiumBooks = books.Where(b => b.Price > 1000).ToList();

            Console.WriteLine("Premium Books (Price > Rs. 1000):");
            premiumBooks.ForEach(b => Console.WriteLine($"{b.Title} - Rs. {b.Price}"));
        }


        // 3. Sorting (OrderBy)
        public static void RunSorting()
        {
            var students = new List<Student>
            {
                new Student { Name = "Krisha" },
                new Student { Name = "Aayush" },
                new Student { Name = "Bikash" },
                new Student { Name = "Saru" }
            };

            var sortedStudents = students.OrderBy(s => s.Name).ToList();

            Console.WriteLine("Students Sorted Alphabetically:");
            sortedStudents.ForEach(s => Console.WriteLine(s.Name));
        }
    }
}
