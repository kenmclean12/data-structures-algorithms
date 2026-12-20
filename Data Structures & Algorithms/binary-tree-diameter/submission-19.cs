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
    private int diameter;
    public int DiameterOfBinaryTree(TreeNode root) {
       GetHeight(root);
       return diameter;
    }

    private int GetHeight(TreeNode root) {
        if (root == null) return 0;

        var left = GetHeight(root.left);
        var right = GetHeight(root.right);
        
        diameter = Math.Max(diameter, left + right);
        return 1 + Math.Max(left, right);
    }
}
