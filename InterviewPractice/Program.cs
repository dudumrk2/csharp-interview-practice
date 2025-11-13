﻿using System;

namespace InterviewPractice
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("╔════════════════════════════════════════════════╗");
            Console.WriteLine("║   C# Interview Practice - LeetCode Solutions  ║");
            Console.WriteLine("╚════════════════════════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine("Available problem categories:");
            Console.WriteLine();
            Console.WriteLine("📦 Arrays:");
            Console.WriteLine("   - TwoSum (LeetCode #1)");
            Console.WriteLine("   - RemoveDuplicates (LeetCode #26)");
            Console.WriteLine();
            Console.WriteLine("🧮 Dynamic Programming:");
            Console.WriteLine("   - ClimbingStairs (LeetCode #70)");
            Console.WriteLine();
            Console.WriteLine("🔗 Linked Lists:");
            Console.WriteLine("   - ReverseLinkedList (LeetCode #206)");
            Console.WriteLine();
            Console.WriteLine("🔍 Searching:");
            Console.WriteLine("   - BinarySearch (LeetCode #704)");
            Console.WriteLine();
            Console.WriteLine("📝 Strings:");
            Console.WriteLine("   - ValidPalindrome (LeetCode #125)");
            Console.WriteLine();
            Console.WriteLine("🌲 Trees:");
            Console.WriteLine("   - MaxDepthBinaryTree (LeetCode #104)");
            Console.WriteLine();
            Console.WriteLine("═══════════════════════════════════════════════");
            Console.WriteLine();
            Console.WriteLine("To run a specific solution:");
            Console.WriteLine("1. Navigate to the solution file");
            Console.WriteLine("2. Each file has its own Main method with test cases");
            Console.WriteLine("3. Or modify this Program.cs to call specific solutions");
            Console.WriteLine();
            Console.WriteLine("Example: Running TwoSum...");
            Console.WriteLine("═══════════════════════════════════════════════");
            Console.WriteLine();

            // Example: Running TwoSum
            InterviewPractice.Arrays.TwoSum.RunTests();
        }
    }
}

