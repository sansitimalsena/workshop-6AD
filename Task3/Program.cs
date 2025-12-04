internal class Program
{
    static void Main(string[] args)
    {
        int[] nums = { 2, 5, 8, 12, 15, 20 };

        Console.WriteLine("Even Numbers:");
        NumberProcessor.ProcessNumbers(nums, n => n % 2 == 0);

        Console.WriteLine("Numbers > 10:");
        NumberProcessor.ProcessNumbers(nums, n => n > 10);
    }
}
