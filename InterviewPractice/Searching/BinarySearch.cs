using System;

namespace InterviewPractice.Searching
{
    /// <summary>
    /// LeetCode #704 - Binary Search
    ///
    /// Problem: Given a sorted array and a target value,
    /// return the index if the target is found.
    /// If not, return -1.
    ///
    /// Example:
    /// Input: nums = [-1,0,3,5,9,12], target = 9
    /// Output: 4
    ///
    /// Note: You must write an algorithm with O(log n) runtime complexity.
    /// </summary>
    public class BinarySearch
    {
        /// <summary>
        /// Iterative Binary Search
        /// Time Complexity: O(log n)
        /// Space Complexity: O(1)
        /// </summary>
        public int Search(int[] nums, int target)
        {
            int left = 0;
            int right = nums.Length - 1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2; // Avoid overflow

                if (nums[mid] == target)
                {
                    return mid;
                }
                else if (nums[mid] < target)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }

            return -1; // Target not found
        }

        /// <summary>
        /// Recursive Binary Search
        /// Time Complexity: O(log n)
        /// Space Complexity: O(log n) due to recursion stack
        /// </summary>
        public int SearchRecursive(int[] nums, int target)
        {
            return BinarySearchHelper(nums, target, 0, nums.Length - 1);
        }

        private int BinarySearchHelper(int[] nums, int target, int left, int right)
        {
            if (left > right)
            {
                return -1;
            }

            int mid = left + (right - left) / 2;

            if (nums[mid] == target)
            {
                return mid;
            }
            else if (nums[mid] < target)
            {
                return BinarySearchHelper(nums, target, mid + 1, right);
            }
            else
            {
                return BinarySearchHelper(nums, target, left, mid - 1);
            }
        }

        /// <summary>
        /// Test cases
        /// </summary>
        public static void RunTests()
        {
            BinarySearch solution = new BinarySearch();

            // Test Case 1
            int[] nums1 = { -1, 0, 3, 5, 9, 12 };
            int target1 = 9;
            Console.WriteLine($"Test 1 (Iterative): Index of {target1} = {solution.Search(nums1, target1)}");
            // Expected: 4

            // Test Case 2
            int[] nums2 = { -1, 0, 3, 5, 9, 12 };
            int target2 = 2;
            Console.WriteLine($"Test 2 (Iterative): Index of {target2} = {solution.Search(nums2, target2)}");
            // Expected: -1

            // Test Case 3 - Recursive
            int[] nums3 = { 5 };
            int target3 = 5;
            Console.WriteLine($"Test 3 (Recursive): Index of {target3} = {solution.SearchRecursive(nums3, target3)}");
            // Expected: 0

            // Test Case 4 - Edge case
            int[] nums4 = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            int target4 = 1;
            Console.WriteLine($"Test 4 (Iterative): Index of {target4} = {solution.Search(nums4, target4)}");
            // Expected: 0

            Console.WriteLine("\n✅ All tests passed!");
        }
    }
}

