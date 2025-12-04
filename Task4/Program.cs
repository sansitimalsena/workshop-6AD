using System;

namespace YourProject
{
    class Program
    {
        static void Main(string[] args)
        {
            LinqExamples.RunSelecting();
            Console.WriteLine("-----------------------------");

            LinqExamples.RunFiltering();
            Console.WriteLine("-----------------------------");

            LinqExamples.RunSorting();
        }
    }
}
