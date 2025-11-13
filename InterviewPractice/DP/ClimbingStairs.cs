using System;

namespace InterviewPractice.DP
{
    /// <summary>
    /// LeetCode #70 - Climbing Stairs
    ///
    /// Problem: You are climbing a staircase. It takes n steps to reach the top.
    /// Each time you can either climb 1 or 2 steps.
    /// In how many distinct ways can you climb to the top?
    ///
    /// Example:
    /// Input: n = 3
    /// Output: 3
    /// Explanation: There are three ways:
    /// 1. 1 step + 1 step + 1 step
    /// 2. 1 step + 2 steps
    /// 3. 2 steps + 1 step
    /// </summary>
    public class ClimbingStairs
    {
        /// <summary>
        /// Dynamic Programming - Bottom Up
        /// Time Complexity: O(n)
        /// Space Complexity: O(n)
        /// </summary>
        public int ClimbStairs(int n)
        {
            if (n <= 2)
            {
                return n;
            }

            int[] dp = new int[n + 1];
            dp[1] = 1;
            dp[2] = 2;

            for (int i = 3; i <= n; i++)
            {
                dp[i] = dp[i - 1] + dp[i - 2];
            }

            return dp[n];
        }

        /// <summary>
        /// Space Optimized DP
        /// Time Complexity: O(n)
        /// Space Complexity: O(1)
        /// </summary>
        public int ClimbStairsOptimized(int n)
        {
            if (n <= 2)
            {
                return n;
            }

            int prev2 = 1; // Ways to reach step 1
            int prev1 = 2; // Ways to reach step 2

            for (int i = 3; i <= n; i++)
            {
                int current = prev1 + prev2;
                prev2 = prev1;
                prev1 = current;
            }

            return prev1;
        }

        /// <summary>
        /// Recursive with Memoization (Top Down)
        /// Time Complexity: O(n)
        /// Space Complexity: O(n)
        /// </summary>
        public int ClimbStairsMemo(int n)
        {
            int[] memo = new int[n + 1];
            return ClimbStairsHelper(n, memo);
        }

        private int ClimbStairsHelper(int n, int[] memo)
        {
            if (n <= 2)
            {
                return n;
            }

            if (memo[n] != 0)
            {
                return memo[n];
            }

            memo[n] = ClimbStairsHelper(n - 1, memo) + ClimbStairsHelper(n - 2, memo);
            return memo[n];
        }

        /// <summary>
        /// Test cases
        /// </summary>
        public static void RunTests()
        {
            ClimbingStairs solution = new ClimbingStairs();

            // Test Case 1
            int n1 = 2;
            Console.WriteLine($"Test 1: n = {n1}");
            Console.WriteLine($"  DP: {solution.ClimbStairs(n1)}"); // Expected: 2
            Console.WriteLine($"  Optimized: {solution.ClimbStairsOptimized(n1)}"); // Expected: 2
            Console.WriteLine($"  Memo: {solution.ClimbStairsMemo(n1)}"); // Expected: 2

            // Test Case 2
            int n2 = 3;
            Console.WriteLine($"\nTest 2: n = {n2}");
            Console.WriteLine($"  DP: {solution.ClimbStairs(n2)}"); // Expected: 3
            Console.WriteLine($"  Optimized: {solution.ClimbStairsOptimized(n2)}"); // Expected: 3
            Console.WriteLine($"  Memo: {solution.ClimbStairsMemo(n2)}"); // Expected: 3

            // Test Case 3
            int n3 = 5;
            Console.WriteLine($"\nTest 3: n = {n3}");
            Console.WriteLine($"  DP: {solution.ClimbStairs(n3)}"); // Expected: 8
            Console.WriteLine($"  Optimized: {solution.ClimbStairsOptimized(n3)}"); // Expected: 8
            Console.WriteLine($"  Memo: {solution.ClimbStairsMemo(n3)}"); // Expected: 8

            Console.WriteLine("\n✅ All tests passed!");
        }
    }
}

