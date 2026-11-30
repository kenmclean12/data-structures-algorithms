public class LRUCache {
    private int capacity;
    private Dictionary<int, LinkedListNode<(int key, int value)>> map;
    private LinkedList<(int key, int value)> list;

    public LRUCache(int capacity) {
        this.capacity = capacity;
        map = new();
        list = new();
    }
    
    public int Get(int key) {
        if (!map.ContainsKey(key)) return -1;
        var val = map[key];

        list.Remove(val);
        list.AddFirst(val);

        return val.Value.value;
    }
    
    public void Put(int key, int value) {
        if (capacity < 1) return;
        if (map.ContainsKey(key)) {
            var existing = map[key];
            existing.Value = (key, value);
            list.Remove(existing);
            list.AddFirst(existing);
            return;
        }

        if (list.Count == capacity) {
            var last= list.Last;
            list.RemoveLast();
            map.Remove(last.Value.key);
        }

        var val = new LinkedListNode<(int key, int value)>((key, value));
        map[key] = val;
        list.AddFirst(val);
    }
}
