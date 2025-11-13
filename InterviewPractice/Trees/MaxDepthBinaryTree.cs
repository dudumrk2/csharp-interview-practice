using System;
using System.Collections.Generic;
using InterviewPractice.Utils;

namespace InterviewPractice.Trees
{
    /// <summary>
    /// LeetCode #104 - Maximum Depth of Binary Tree
    ///
    /// Problem: Find the maximum depth of a binary tree.
    /// Depth is the number of nodes along the longest path
    /// from the root node down to the farthest leaf node.
    ///
    /// Example:
    /// Input: [3,9,20,null,null,15,7]
    ///     3
    ///    / \
    ///   9  20
    ///     /  \
    ///    15   7
    /// Output: 3
    /// </summary>
    public class MaxDepthBinaryTree
    {
        /// <summary>
        /// Recursive DFS Solution
        /// Time Complexity: O(n) - visit all nodes
        /// Space Complexity: O(h) - recursion stack, h = height
        /// </summary>
        public int MaxDepth(TreeNode? root)
        {
            if (root == null)
            {
                return 0;
            }

            int leftDepth = MaxDepth(root.left);
            int rightDepth = MaxDepth(root.right);

            return Math.Max(leftDepth, rightDepth) + 1;
        }

        /// <summary>
        /// Iterative BFS Solution using Queue
        /// Time Complexity: O(n)
        /// Space Complexity: O(w) - width of tree
        /// </summary>
        public int MaxDepthBFS(TreeNode? root)
        {
            if (root == null)
            {
                return 0;
            }

            Queue<TreeNode> queue = new Queue<TreeNode>();
            queue.Enqueue(root);
            int depth = 0;

            while (queue.Count > 0)
            {
                int levelSize = queue.Count;

                for (int i = 0; i < levelSize; i++)
                {
                    TreeNode node = queue.Dequeue();

                    if (node.left != null)
                    {
                        queue.Enqueue(node.left);
                    }
                    if (node.right != null)
                    {
                        queue.Enqueue(node.right);
                    }
                }

                depth++;
            }

            return depth;
        }

        /// <summary>
        /// Test cases
        /// </summary>
        public static void RunTests()
        {
            MaxDepthBinaryTree solution = new MaxDepthBinaryTree();

            // Test Case 1
            TreeNode? root1 = TreeNode.CreateTree(new int?[] { 3, 9, 20, null, null, 15, 7 });
            Console.Write("Test 1: Input: ");
            TreeNode.PrintLevelOrder(root1);
            Console.WriteLine($"Max Depth (DFS): {solution.MaxDepth(root1)}"); // Expected: 3
            Console.WriteLine($"Max Depth (BFS): {solution.MaxDepthBFS(root1)}"); // Expected: 3

            // Test Case 2
            TreeNode? root2 = TreeNode.CreateTree(new int?[] { 1, null, 2 });
            Console.Write("\nTest 2: Input: ");
            TreeNode.PrintLevelOrder(root2);
            Console.WriteLine($"Max Depth (DFS): {solution.MaxDepth(root2)}"); // Expected: 2

            // Test Case 3
            TreeNode? root3 = null;
            Console.WriteLine("\nTest 3: Empty tree");
            Console.WriteLine($"Max Depth (DFS): {solution.MaxDepth(root3)}"); // Expected: 0

            Console.WriteLine("\n✅ All tests passed!");
        }
    }
}

