public class Solution {
    public int LastStoneWeight(int[] stones) {
        PriorityQueue<int, int> pq = new();
        foreach (int stone in stones) pq.Enqueue(stone, -stone);

        while (pq.Count > 1) {
            int y = pq.Dequeue();
            int x = pq.Dequeue();
            int diff = y - x;

            if (x == y) continue;
            pq.Enqueue(diff, -diff);
        }

        return pq.Count == 0 ? 0 : pq.Dequeue();
    }
}
