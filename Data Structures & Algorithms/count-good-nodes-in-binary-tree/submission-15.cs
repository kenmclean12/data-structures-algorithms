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
    private int count = 0;
    public int GoodNodes(TreeNode root) {
        Dfs(root, int.MinValue);
        return count;
    }

    private void Dfs(TreeNode root, int maxSoFar) {
        if (root == null) return;

        if (root.val >= maxSoFar) count++;
        maxSoFar = Math.Max(maxSoFar, root.val);

        Dfs(root.left, maxSoFar);
        Dfs(root.right, maxSoFar);
    }
}
