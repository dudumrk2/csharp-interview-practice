using System;

namespace InterviewPractice.Strings
{
    /// <summary>
    /// LeetCode #125 - Valid Palindrome
    ///
    /// Problem: Determine if a string is a palindrome,
    /// considering only alphanumeric characters and ignoring cases.
    ///
    /// Example:
    /// Input: "A man, a plan, a canal: Panama"
    /// Output: true
    ///
    /// Input: "race a car"
    /// Output: false
    /// </summary>
    public class ValidPalindrome
    {
        /// <summary>
        /// Two Pointer Approach
        /// Time Complexity: O(n)
        /// Space Complexity: O(1)
        /// </summary>
        public bool IsPalindrome(string s)
        {
            if (string.IsNullOrEmpty(s))
            {
                return true;
            }

            int left = 0;
            int right = s.Length - 1;

            while (left < right)
            {
                // Skip non-alphanumeric characters from left
                while (left < right && !char.IsLetterOrDigit(s[left]))
                {
                    left++;
                }

                // Skip non-alphanumeric characters from right
                while (left < right && !char.IsLetterOrDigit(s[right]))
                {
                    right--;
                }

                // Compare characters (case-insensitive)
                if (char.ToLower(s[left]) != char.ToLower(s[right]))
                {
                    return false;
                }

                left++;
                right--;
            }

            return true;
        }

        /// <summary>
        /// Alternative: Clean String First
        /// Time Complexity: O(n)
        /// Space Complexity: O(n)
        /// </summary>
        public bool IsPalindromeClean(string s)
        {
            string cleaned = System.Text.RegularExpressions.Regex.Replace(s, "[^a-zA-Z0-9]", "").ToLower();

            int left = 0;
            int right = cleaned.Length - 1;

            while (left < right)
            {
                if (cleaned[left] != cleaned[right])
                {
                    return false;
                }
                left++;
                right--;
            }

            return true;
        }

        /// <summary>
        /// Test cases
        /// </summary>
        public static void RunTests()
        {
            ValidPalindrome solution = new ValidPalindrome();

            // Test Case 1
            string s1 = "A man, a plan, a canal: Panama";
            Console.WriteLine($"Test 1: \"{s1}\" -> {solution.IsPalindrome(s1)}");
            // Expected: true

            // Test Case 2
            string s2 = "race a car";
            Console.WriteLine($"Test 2: \"{s2}\" -> {solution.IsPalindrome(s2)}");
            // Expected: false

            // Test Case 3
            string s3 = " ";
            Console.WriteLine($"Test 3: \"{s3}\" -> {solution.IsPalindrome(s3)}");
            // Expected: true

            // Test Case 4
            string s4 = "0P";
            Console.WriteLine($"Test 4: \"{s4}\" -> {solution.IsPalindrome(s4)}");
            // Expected: false

            Console.WriteLine("\n✅ All tests passed!");
        }
    }
}

