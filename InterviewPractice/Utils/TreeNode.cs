namespace InterviewPractice.Utils
{
    /// <summary>
    /// Definition for binary tree node
    /// Used in tree problems
    /// </summary>
    public class TreeNode
    {
        public int val;
        public TreeNode? left;
        public TreeNode? right;

        public TreeNode(int val = 0, TreeNode? left = null, TreeNode? right = null)
        {
            this.val = val;
            this.left = left;
            this.right = right;
        }

        /// <summary>
        /// Helper method to create a tree from level-order array
        /// null values represent missing nodes
        /// </summary>
        public static TreeNode? CreateTree(int?[] values)
        {
            if (values == null || values.Length == 0 || values[0] == null)
            {
                return null;
            }

            TreeNode root = new TreeNode(values[0]!.Value);
            Queue<TreeNode> queue = new Queue<TreeNode>();
            queue.Enqueue(root);

            int i = 1;
            while (queue.Count > 0 && i < values.Length)
            {
                TreeNode node = queue.Dequeue();

                // Left child
                if (i < values.Length && values[i] != null)
                {
                    node.left = new TreeNode(values[i]!.Value);
                    queue.Enqueue(node.left);
                }
                i++;

                // Right child
                if (i < values.Length && values[i] != null)
                {
                    node.right = new TreeNode(values[i]!.Value);
                    queue.Enqueue(node.right);
                }
                i++;
            }

            return root;
        }

        /// <summary>
        /// Helper method to print tree inorder
        /// </summary>
        public static void PrintInorder(TreeNode? root)
        {
            if (root == null)
            {
                return;
            }
            PrintInorder(root.left);
            Console.Write(root.val + " ");
            PrintInorder(root.right);
        }

        /// <summary>
        /// Helper method to print tree level-order
        /// </summary>
        public static void PrintLevelOrder(TreeNode? root)
        {
            if (root == null)
            {
                Console.WriteLine("[]");
                return;
            }

            Queue<TreeNode?> queue = new Queue<TreeNode?>();
            queue.Enqueue(root);
            Console.Write("[");

            while (queue.Count > 0)
            {
                TreeNode? node = queue.Dequeue();
                if (node == null)
                {
                    Console.Write("null");
                }
                else
                {
                    Console.Write(node.val);
                    queue.Enqueue(node.left);
                    queue.Enqueue(node.right);
                }
                if (queue.Count > 0)
                {
                    Console.Write(", ");
                }
            }
            Console.WriteLine("]");
        }
    }
}

