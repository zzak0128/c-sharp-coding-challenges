using System.Text;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Calling Reverse String");

        string stringToReverse = "This string shoudl be reversed";

        Console.WriteLine($"Original String: {stringToReverse}");
        Console.WriteLine($"Reversed String: {ReverseString("stringToReverse")}");
    }

    // Challenge: Reverse a string manually
    public static string ReverseString(string input)
    {
        // Your implementation here:
        // - Don't use string.Reverse()
        // - Don't use Array.Reverse()
        // - Consider null/empty strings
        // - Consider Unicode characters

        if (string.IsNullOrEmpty(input))
        {
            return string.Empty;
        }
        
        StringBuilder sb = new();
        for (int i = input.Length - 1; i >= 0; i--)
        {
            sb.Append(input[i]);
        }

        return sb.ToString();
    }
}