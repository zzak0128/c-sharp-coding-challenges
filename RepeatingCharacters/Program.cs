internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Calling FindFirstNonRepeatingChar Method");
        string test = "Calling it out.";
        string testTwo = string.Empty;
        string testThree = "no rep cha";
        char? repeatedChar = FindFirstNonRepeatingChar(testThree);
        string message = "";
        if (repeatedChar is null)
        {
            message = "No repeating characters have been found";
        }
        else
        {
            message = $"The repeated character is: {repeatedChar}";
        }

        Console.WriteLine(message);
    }

    // Challenge: Find first non-repeating character
    public static char? FindFirstNonRepeatingChar(string input)
    {
        // Your implementation here:
        // - Return the first character that appears exactly once
        // - Return null if no such character exists
        // - Consider time and space complexity
        char? output = null;

        char[] foundChars = [];
        foreach (var character in input.ToCharArray())
        {
            if (character == ' ')
            {
                continue;
            }

            if (foundChars.Contains(character))
                {
                    output = character;
                    return output;
                }
                else
                {
                    foundChars = foundChars.Append(character).ToArray();
                }
        }

        return output;

    }
}