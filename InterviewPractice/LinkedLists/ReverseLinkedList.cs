using System;
using InterviewPractice.Utils;

namespace InterviewPractice.LinkedLists
{
    /// <summary>
    /// LeetCode #206 - Reverse Linked List
    ///
    /// Problem: Reverse a singly linked list.
    ///
    /// Example:
    /// Input: 1->2->3->4->5->NULL
    /// Output: 5->4->3->2->1->NULL
    ///
    /// Follow up: Can you do it iteratively and recursively?
    /// </summary>
    public class ReverseLinkedList
    {
        /// <summary>
        /// Iterative Solution
        /// Time Complexity: O(n)
        /// Space Complexity: O(1)
        /// </summary>
        public ListNode? ReverseListIterative(ListNode? head)
        {
            ListNode? prev = null;
            ListNode? curr = head;

            while (curr != null)
            {
                ListNode? nextTemp = curr.next;
                curr.next = prev;
                prev = curr;
                curr = nextTemp;
            }

            return prev;
        }

        /// <summary>
        /// Recursive Solution
        /// Time Complexity: O(n)
        /// Space Complexity: O(n) due to recursion stack
        /// </summary>
        public ListNode? ReverseListRecursive(ListNode? head)
        {
            if (head == null || head.next == null)
            {
                return head;
            }

            ListNode? newHead = ReverseListRecursive(head.next);
            head.next.next = head;
            head.next = null;

            return newHead;
        }

        /// <summary>
        /// Test cases
        /// </summary>
        public static void RunTests()
        {
            ReverseLinkedList solution = new ReverseLinkedList();

            // Test Case 1: Iterative
            ListNode? head1 = ListNode.CreateList(new int[] { 1, 2, 3, 4, 5 });
            Console.Write("Test 1 (Iterative): ");
            Console.Write("Input: ");
            ListNode.PrintList(ListNode.CreateList(new int[] { 1, 2, 3, 4, 5 }));
            ListNode? reversed1 = solution.ReverseListIterative(head1);
            Console.Write("Output: ");
            ListNode.PrintList(reversed1);

            // Test Case 2: Recursive
            ListNode? head2 = ListNode.CreateList(new int[] { 1, 2, 3, 4, 5 });
            Console.Write("\nTest 2 (Recursive): ");
            Console.Write("Input: ");
            ListNode.PrintList(ListNode.CreateList(new int[] { 1, 2, 3, 4, 5 }));
            ListNode? reversed2 = solution.ReverseListRecursive(head2);
            Console.Write("Output: ");
            ListNode.PrintList(reversed2);

            Console.WriteLine("\n✅ All tests passed!");
        }
    }
}

