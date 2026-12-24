public class MedianFinder {
    private PriorityQueue<int, int> lower;
    private PriorityQueue<int, int> upper;

    public MedianFinder() {
        lower = new();
        upper = new();
    }
    
    public void AddNum(int num) {
        lower.Enqueue(num, -num);

        if (upper.Count > 0 && lower.Peek() > upper.Peek())
        {
            int val = lower.Dequeue();
            upper.Enqueue(val, val);
        }

        if (lower.Count > upper.Count + 1)
        {
            int val = lower.Dequeue();
            upper.Enqueue(val, val);
        }
        else if (upper.Count > lower.Count)
        {
            int val = upper.Dequeue();
            lower.Enqueue(val, -val);
        }
    }
    
    public double FindMedian() {
        if (lower.Count > upper.Count) return lower.Peek();
        return ((double)lower.Peek() + upper.Peek()) / 2;
    }
}
