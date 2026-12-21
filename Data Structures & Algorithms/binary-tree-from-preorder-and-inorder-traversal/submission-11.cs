public class Solution {
    private int preIndex = 0;
    private Dictionary<int, int> inorderMap = new();

    public TreeNode BuildTree(int[] preorder, int[] inorder) {
        for (int i = 0; i < inorder.Length; i++) {
            inorderMap[inorder[i]] = i;
        }

        return Build(preorder, 0, inorder.Length - 1);
    }

    private TreeNode Build(int[] preorder, int left, int right) {
        if (left > right) return null;

        int rootVal = preorder[preIndex];
        TreeNode root = new(rootVal);
        preIndex++;

        int mid = inorderMap[rootVal];

        root.left = Build(preorder, left, mid - 1);
        root.right = Build(preorder, mid + 1, right);

        return root;
    }
}