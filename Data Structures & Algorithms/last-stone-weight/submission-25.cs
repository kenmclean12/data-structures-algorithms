public class Solution {
    public int LastStoneWeight(int[] stones) {
        PriorityQueue<int, int> pq = new();
        foreach (int stone in stones) pq.Enqueue(stone, -stone);

        while (pq.Count > 1) {
            int y = pq.Dequeue();
            int x = pq.Dequeue();

            if (x == y) continue;
            if (x < y) {
                int newWeight = y - x;
                pq.Enqueue(newWeight, -newWeight);
            }
        }

        return pq.Count == 0 ? 0 : pq.Peek();
    }
}
