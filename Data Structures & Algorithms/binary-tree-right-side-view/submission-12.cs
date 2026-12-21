/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */

public class Solution {
    public List<int> RightSideView(TreeNode root) {
        List<int> result = new();
        if (root == null) return result;

        Queue<TreeNode> queue = new();
        queue.Enqueue(root);

        while (queue.Count > 0) {
            int c = queue.Count;
            for (int i = 0; i < c; i++) {
                var node = queue.Dequeue();
                if (i == c - 1) result.Add(node.val);
                if (node.left is not null) queue.Enqueue(node.left);
                if (node.right is not null) queue.Enqueue(node.right);
            }
        }

        return result;
    }
}
