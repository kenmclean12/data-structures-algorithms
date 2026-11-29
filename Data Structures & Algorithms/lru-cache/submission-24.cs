public class LRUCache {
    private int capacity;
    private Dictionary<int, LinkedListNode<(int key, int value)>> map;
    private LinkedList<(int key, int value)> lruList;

    public LRUCache(int capacity) {
        this.capacity = capacity;
        this.map = new();
        this.lruList = new();
    }
    
    public int Get(int key) {
        if (!map.ContainsKey(key)) return -1;
        var node = map[key];

        lruList.Remove(node);
        lruList.AddFirst(node);

        return node.Value.value;
    }
    
    public void Put(int key, int value) {
        if (capacity <= 0) return;

        var val = new LinkedListNode<(int key, int value)>((key, value));
        if (map.ContainsKey(key)) {
            var node = map[key];
            node.Value = (key, value);
            lruList.Remove(node);
            lruList.AddFirst(node);
            return;
        } else {
            if (map.Count == capacity) {
                var lruNode = lruList.Last;
                map.Remove(lruNode.Value.key);
                lruList.RemoveLast();
            }

            var newNode = new LinkedListNode<(int key, int value)>((key, value));
            map[key] = newNode;
            lruList.AddFirst(newNode);
        }
    }
}
