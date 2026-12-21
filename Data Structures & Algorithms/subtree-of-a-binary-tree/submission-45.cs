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
    public bool IsSubtree(TreeNode root, TreeNode subRoot) {
       if (subRoot is null) return true;
       if (root is null) return false;

       if (IsSameTree(root, subRoot)) return true;

       return IsSubtree(root.left, subRoot) || IsSubtree(root.right, subRoot);
    }

    private bool IsSameTree(TreeNode tree1, TreeNode tree2) {
        if (tree1 is null && tree2 is null) return true;
        if (tree1 is null || tree2 is null) return false;

        var left = IsSameTree(tree1.left, tree2.left);
        var right = IsSameTree(tree1.right, tree2.right);

        return tree1.val == tree2.val && left && right;
    }
}
