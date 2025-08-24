internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Call Get Array Length here.");
        int[] testArray = [1,2,3,43,5,6,7];
        int[] testArray2 = [];
        Console.WriteLine($"Empty array length = {GetArrayLength(testArray2)}");
        Console.WriteLine($"Populated array length = {GetArrayLength(testArray)}");
    }

    // Challenge: Find array length without using .Length property
    public static int GetArrayLength<T>(T[] array)
    {
        // Your implementation here
        // - Don't use array.Length
        // - Don't use array.Count()
        int output = 0;

        if (array == null)
        {
            return 0;
        }

        foreach (var _ in array)
        {
            output++;
        }

        return output;
    }
}