internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Task 1: Calculate Delegate ===");

        // Create delegate instances
        Calculate calcAdd = Calculator.Add;
        Calculate calcSub = Calculator.Subtract;

        Console.WriteLine("Add: " + calcAdd(10, 5));
        Console.WriteLine("Subtract: " + calcSub(10, 5));



        Console.WriteLine("\n=== Task 2: DiscountStrategy Delegate ===");

        double price = 1000;

        DiscountStrategy festival = DiscountService.FestivalDiscount;
        DiscountStrategy seasonal = DiscountService.SeasonalDiscount;
        DiscountStrategy noOffer = DiscountService.NoDiscount;

        Console.WriteLine("Festival Discount: " + festival(price));
        Console.WriteLine("Seasonal Discount: " + seasonal(price));
        Console.WriteLine("No Discount: " + noOffer(price));
    }
}
