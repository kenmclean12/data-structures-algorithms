public class LRUCache {
    private int capacity;
    private Dictionary<int, LinkedListNode<(int key, int value)>> map;
    private LinkedList<(int key, int value)> lru;

    public LRUCache(int capacity) {
       this.capacity = capacity;
       this.map = new();
       this.lru = new();
    }
    
    public int Get(int key) {
       if (!map.ContainsKey(key)) return -1;

       var node = map[key];
       lru.Remove(node);
       lru.AddFirst(node);

       return node.Value.value;
    }
    
    public void Put(int key, int value) {
        if (capacity < 1) return;
        if (map.ContainsKey(key)) {
            var existing = map[key];
            existing.Value = (key, value);
            lru.Remove(existing);
            lru.AddFirst(existing);
            return;
        }

        while (lru.Count >= capacity) {
            var last = lru.Last;
            map.Remove(last.Value.key);
            lru.Remove(last);
        }
        
        map[key] = new LinkedListNode<(int key, int value)>((key, value));
        lru.AddFirst(map[key]);
    }
}
