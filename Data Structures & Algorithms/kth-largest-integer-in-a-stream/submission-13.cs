public class KthLargest {
    private int k;
    private PriorityQueue<int, int> pq;

    public KthLargest(int k, int[] nums) {
        this.k = k;
        this.pq = new();
        foreach (int num in nums) {
            pq.Enqueue(num, num);
            if (pq.Count > k) {
                pq.Dequeue();
            }
        }
    }
    
    public int Add(int val) {
        pq.Enqueue(val, val);
        if (pq.Count > k) {
            pq.Dequeue();
        }

        return pq.Peek();
    }
}
