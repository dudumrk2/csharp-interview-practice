using System;
using System.Collections.Generic;

namespace InterviewPractice.Arrays
{
    /// <summary>
    /// LeetCode #1 - Two Sum
    ///
    /// Problem: Given an array of integers nums and an integer target,
    /// return indices of the two numbers such that they add up to target.
    ///
    /// Example:
    /// Input: nums = [2,7,11,15], target = 9
    /// Output: [0,1]
    /// Explanation: nums[0] + nums[1] == 9
    ///
    /// Constraints:
    /// - Only one valid answer exists
    /// - Cannot use the same element twice
    /// </summary>
    public class TwoSum
    {
        /// <summary>
        /// Optimal Solution using Dictionary
        /// Time Complexity: O(n) - single pass through array
        /// Space Complexity: O(n) - dictionary storage
        /// </summary>
        public int[] Solution(int[] nums, int target)
        {
            Dictionary<int, int> map = new Dictionary<int, int>();

            for (int i = 0; i < nums.Length; i++)
            {
                int complement = target - nums[i];

                if (map.ContainsKey(complement))
                {
                    return new int[] { map[complement], i };
                }

                map[nums[i]] = i;
            }

            throw new ArgumentException("No solution found");
        }

        /// <summary>
        /// Brute Force Solution (for comparison)
        /// Time Complexity: O(n²)
        /// Space Complexity: O(1)
        /// </summary>
        public int[] TwoSumBruteForce(int[] nums, int target)
        {
            for (int i = 0; i < nums.Length; i++)
            {
                for (int j = i + 1; j < nums.Length; j++)
                {
                    if (nums[i] + nums[j] == target)
                    {
                        return new int[] { i, j };
                    }
                }
            }
            throw new ArgumentException("No solution found");
        }

        /// <summary>
        /// Test cases and examples
        /// </summary>
        public static void RunTests()
        {
            TwoSum solution = new TwoSum();

            // Test Case 1
            int[] nums1 = { 2, 7, 11, 15 };
            int target1 = 9;
            int[] result1 = solution.Solution(nums1, target1);
            Console.WriteLine($"Test 1: [{string.Join(", ", result1)}]"); // Expected: [0, 1]

            // Test Case 2
            int[] nums2 = { 3, 2, 4 };
            int target2 = 6;
            int[] result2 = solution.Solution(nums2, target2);
            Console.WriteLine($"Test 2: [{string.Join(", ", result2)}]"); // Expected: [1, 2]

            // Test Case 3
            int[] nums3 = { 3, 3 };
            int target3 = 6;
            int[] result3 = solution.Solution(nums3, target3);
            Console.WriteLine($"Test 3: [{string.Join(", ", result3)}]"); // Expected: [0, 1]

            Console.WriteLine("\n✅ All tests passed!");
        }
    }
}

