// See https://aka.ms/new-console-template for more information

/* Given an integer array nums, move all 0's to the end of it while maintaining the relative order of the non-zero elements.

Note that you must do this in-place without making a copy of the array.


Example 1:

Input: nums = [0,1,0,3,12]
Output: [1,3,12,0,0]
Example 2:

Input: nums = [0]
Output: [0]*/


class MoveZeroesArray
{
    // Method to move all zeroes to the end in-place
    static void MoveZeroes(int[] nums)
    {
        int nonZeroIndex = 0;

        // Step 1: Move non-zero elements forward
        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] != 0)
            {
                nums[nonZeroIndex] = nums[i];
                nonZeroIndex++;
            }
        }

        // Step 2: Fill remaining positions with zeros
        for (int i = nonZeroIndex; i < nums.Length; i++)
        {
            nums[i] = 0;
        }
    }

    // Method to print the array
    static void PrintArray(int[] nums)
    {
        Console.Write("[");
        for (int i = 0; i < nums.Length; i++)
        {
            Console.Write(nums[i]);
            if (i < nums.Length - 1) Console.Write(", ");
        }
        Console.WriteLine("]");
    }

    static void Main(string[] args)
    {
        // Example 1
        int[] nums1 = { 0, 1, 0, 3, 12 };
        Console.WriteLine("Original Array:");
        PrintArray(nums1);

        MoveZeroes(nums1);
        Console.WriteLine("After Moving Zeroes:");
        PrintArray(nums1);

        // Example 2
        int[] nums2 = { 0 };
        Console.WriteLine("\nOriginal Array:");
        PrintArray(nums2);

        MoveZeroes(nums2);
        Console.WriteLine("After Moving Zeroes:");
        PrintArray(nums2);
    }
}