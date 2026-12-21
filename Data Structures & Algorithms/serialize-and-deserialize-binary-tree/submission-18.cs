public class Codec {
    public string Serialize(TreeNode root) {
        List<string> values = new();
        if (root == null) return "";

        Queue<TreeNode> queue = new();
        queue.Enqueue(root);

        while (queue.Count > 0) {
            int c = queue.Count;
            for (int i = 0; i < c; i++) {
                var node = queue.Dequeue();
                if (node == null) {
                    values.Add("N");
                    continue;
                }

                values.Add(node.val.ToString());
                queue.Enqueue(node.left);
                queue.Enqueue(node.right);
            }
        }

        return String.Join(",", values);
    }

    public TreeNode Deserialize(string data) {
        if (data.Length == 0) return null;
        string[] split = data.Split(",");

        Queue<TreeNode> queue = new();
        TreeNode root = new TreeNode(int.Parse(split[0]));
        queue.Enqueue(root);

        int i = 1;

        while (queue.Count > 0) {
            var node = queue.Dequeue();
            if (split[i] != "N") {
                node.left = new TreeNode(int.Parse(split[i]));
                queue.Enqueue(node.left);
            }
            i++;

            if (split[i] != "N") {
                node.right = new TreeNode(int.Parse(split[i]));
                queue.Enqueue(node.right);
            }
            i++;
        }

        return root;
    }
}