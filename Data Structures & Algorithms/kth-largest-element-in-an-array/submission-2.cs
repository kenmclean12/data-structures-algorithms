public class Solution {
    public int FindKthLargest(int[] nums, int k) {
        PriorityQueue<int, int> pq = new();
        foreach (int num in nums) pq.Enqueue(num, -num);

        int counter = 0;
        for (int i = 0; i < k && pq.Count > 0; i++) {
            int val = pq.Dequeue();
            counter++;
            if (counter == k) return val;
        }

        return -1;
    }
}
