internal class Program
{
    private static void Main(string[] args)
    {
        int[] sortedArray = [2, 3, 6, 12, 14, 54, 68, 79, 99, 100];
        Console.WriteLine($"Running Binary search");
        System.Console.WriteLine(BinarySearch(sortedArray, 6));
    }

    // Challenge: Implement binary search
    public static int BinarySearch(int[] sortedArray, int target)
    {
        // Your implementation here:
        // - Return index of target if found
        // - Return -1 if not found
        // - Assume array is already sorted
        // - Don't use Array.BinarySearch()
        int left = 0;
        int right = sortedArray.Length - 1;
        int checks = 0;

        while (left <= right)
        {
            checks++;
            System.Console.WriteLine($"Check iteration = {checks}");
            int mid = left + (right - left) / 2;

            // if mid matches target
            if (sortedArray[mid] == target)
            {
                return mid;
            }

            if (sortedArray[mid] < target)
            {
                left = mid + 1;
            }
            else
            {
                right = mid - 1;
            }
        }

        // target number does not exist in the array
        return -1;
    }
}