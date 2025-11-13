namespace InterviewPractice.Utils
{
    /// <summary>
    /// Definition for singly-linked list node
    /// Used in linked list problems
    /// </summary>
    public class ListNode
    {
        public int val;
        public ListNode? next;

        public ListNode(int val = 0, ListNode? next = null)
        {
            this.val = val;
            this.next = next;
        }

        /// <summary>
        /// Helper method to create a linked list from an array
        /// </summary>
        public static ListNode? CreateList(int[] values)
        {
            if (values == null || values.Length == 0)
            {
                return null;
            }

            ListNode dummy = new ListNode(0);
            ListNode current = dummy;

            foreach (int val in values)
            {
                current.next = new ListNode(val);
                current = current.next;
            }

            return dummy.next;
        }

        /// <summary>
        /// Helper method to print a linked list
        /// </summary>
        public static void PrintList(ListNode? head)
        {
            ListNode? current = head;
            while (current != null)
            {
                Console.Write(current.val);
                if (current.next != null)
                {
                    Console.Write(" -> ");
                }
                current = current.next;
            }
            Console.WriteLine(" -> NULL");
        }

        /// <summary>
        /// Helper method to get list length
        /// </summary>
        public static int GetLength(ListNode? head)
        {
            int length = 0;
            ListNode? current = head;
            while (current != null)
            {
                length++;
                current = current.next;
            }
            return length;
        }

        /// <summary>
        /// Helper method to compare two lists
        /// </summary>
        public static bool AreEqual(ListNode? l1, ListNode? l2)
        {
            while (l1 != null && l2 != null)
            {
                if (l1.val != l2.val)
                {
                    return false;
                }
                l1 = l1.next;
                l2 = l2.next;
            }
            return l1 == null && l2 == null;
        }
    }
}

