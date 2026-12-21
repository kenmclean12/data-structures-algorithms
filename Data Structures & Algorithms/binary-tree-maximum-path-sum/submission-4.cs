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
    private int maxSum = int.MinValue;

    public int MaxPathSum(TreeNode root) {
        GetMaxGain(root);
        return maxSum;
    }

    private int GetMaxGain(TreeNode root) {
        if (root == null) return 0;

        var left = Math.Max(0, GetMaxGain(root.left));
        var right = Math.Max(0, GetMaxGain(root.right));

        maxSum = Math.Max(maxSum, root.val + left + right);

        return root.val + Math.Max(left, right);
    }
}