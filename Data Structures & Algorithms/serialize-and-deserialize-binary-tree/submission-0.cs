public class Codec {

    public string Serialize(TreeNode root) {
        if (root == null) return "N";

        List<string> result = new();
        Queue<TreeNode> queue = new();
        queue.Enqueue(root);

        while (queue.Count > 0) {
            TreeNode node = queue.Dequeue();

            if (node == null) {
                result.Add("N");
                continue;
            }

            result.Add(node.val.ToString());

            queue.Enqueue(node.left);
            queue.Enqueue(node.right);
        }

        return string.Join(",", result);
    }

    public TreeNode Deserialize(string data) {
        string[] values = data.Split(',');

        if (values[0] == "N") return null;

        TreeNode root = new(int.Parse(values[0]));
        Queue<TreeNode> queue = new();
        queue.Enqueue(root);

        int i = 1;

        while (queue.Count > 0) {
            TreeNode node = queue.Dequeue();

            if (values[i] != "N") {
                node.left = new TreeNode(int.Parse(values[i]));
                queue.Enqueue(node.left);
            }
            i++;

            if (values[i] != "N") {
                node.right = new TreeNode(int.Parse(values[i]));
                queue.Enqueue(node.right);
            }
            i++;
        }

        return root;
    }
}