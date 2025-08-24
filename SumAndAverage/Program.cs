// Challenge: Calculate sum and average manually
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

internal class Program
{
    private static void Main(string[] args)
    {
         int[] numbers = [3, 6, 10, 9, 14];
        // int[] numbers = [];

        (int sum, double average) sumAndAverage = (0, 0);
        try
        {
            sumAndAverage = CalculateSumAndAverage(numbers);
            Console.WriteLine($"The sum of the numbers is {sumAndAverage.sum}");
            Console.WriteLine($"The average the numbers is {sumAndAverage.average}");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("The list of numbers is empty and the average cannot be calculated.");
        }
    }

    public static (int sum, double average) CalculateSumAndAverage(int[] numbers)
    {
        // Your implementation here:
        // - Don't use LINQ methods like Sum() or Average()
        // - Handle edge cases (empty array)
        // - Consider overflow possibilities
        int sum = 0;
        for (int i = 0; i < numbers.Length; i++)
        {
            sum += numbers[i];
        }

        int numberCount = numbers.Length;
        double average = sum / numberCount;

        return (sum, average);
    }
}