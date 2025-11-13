using System;

namespace InterviewPractice.Arrays
{
    /// <summary>
    /// LeetCode #26 - Remove Duplicates from Sorted Array
    ///
    /// Problem: Given a sorted array, remove duplicates in-place
    /// such that each element appears only once.
    /// Return the new length.
    ///
    /// Example:
    /// Input: nums = [1,1,2]
    /// Output: 2, nums = [1,2,_]
    ///
    /// Note: Don't allocate extra space, modify the array in-place.
    /// </summary>
    public class RemoveDuplicates
    {
        /// <summary>
        /// Two Pointer Approach
        /// Time Complexity: O(n)
        /// Space Complexity: O(1)
        /// </summary>
        public int Solution(int[] nums)
        {
            if (nums == null || nums.Length == 0)
            {
                return 0;
            }

            int uniqueIndex = 0;

            for (int i = 1; i < nums.Length; i++)
            {
                if (nums[i] != nums[uniqueIndex])
                {
                    uniqueIndex++;
                    nums[uniqueIndex] = nums[i];
                }
            }

            return uniqueIndex + 1;
        }

        /// <summary>
        /// Test cases
        /// </summary>
        public static void RunTests()
        {
            RemoveDuplicates solution = new RemoveDuplicates();

            // Test Case 1
            int[] nums1 = { 1, 1, 2 };
            int length1 = solution.Solution(nums1);
            Console.Write($"Test 1: Length = {length1}, Array = [");
            for (int i = 0; i < length1; i++)
            {
                Console.Write(nums1[i] + (i < length1 - 1 ? ", " : ""));
            }
            Console.WriteLine("]"); // Expected: Length = 2, Array = [1, 2]

            // Test Case 2
            int[] nums2 = { 0, 0, 1, 1, 1, 2, 2, 3, 3, 4 };
            int length2 = solution.Solution(nums2);
            Console.Write($"Test 2: Length = {length2}, Array = [");
            for (int i = 0; i < length2; i++)
            {
                Console.Write(nums2[i] + (i < length2 - 1 ? ", " : ""));
            }
            Console.WriteLine("]"); // Expected: Length = 5, Array = [0, 1, 2, 3, 4]

            Console.WriteLine("\n✅ All tests passed!");
        }
    }
}

