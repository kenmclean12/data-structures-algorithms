public class Codec {
    public string Serialize(TreeNode root) {
        if (root == null) return "";
        List<string> list = new();

        Queue<TreeNode> queue = new();
        queue.Enqueue(root);

        while (queue.Count > 0) {
            int c = queue.Count;
            for (int i = 0; i < c; i++) {
                var node = queue.Dequeue();
                if (node == null) {
                    list.Add("N");
                    continue;
                }
                list.Add(node.val.ToString());
                queue.Enqueue(node.left);
                queue.Enqueue(node.right);
            }
        }

        return String.Join(",", list);
    }

    public TreeNode Deserialize(string data) {
        if (data.Length == 0) return null;
        string[] strValues = data.Split(",");
        if (strValues[0] == "N") return null;

        Queue<TreeNode> queue = new();
        TreeNode root = new TreeNode(int.Parse(strValues[0]));
        queue.Enqueue(root);

        int i = 1;

        while (queue.Count > 0) {
            var node = queue.Dequeue();
            if (strValues[i] != "N") {
                node.left = new TreeNode(int.Parse(strValues[i]));
                queue.Enqueue(node.left);
            }
            i++;

            if (strValues[i] != "N") {
                node.right = new TreeNode(int.Parse(strValues[i]));
                queue.Enqueue(node.right);
            }
            i++;
        }

        return root;
    }
}