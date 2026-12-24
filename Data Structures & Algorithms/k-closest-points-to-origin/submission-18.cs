public class Solution {
    public int[][] KClosest(int[][] points, int k) {
        PriorityQueue<int[], int> pq = new();
        int rows = points.Length;
        int cols = points[0].Length;

        foreach (int[] point in points) {
            int x = point[0];
            int y = point[1];
            int dist = (x * x) + (y * y);
            pq.Enqueue(point, dist);
        }

        List<int[]> result = new List<int[]>();
        for (int i = 0; i < k; i++) {
            result.Add(pq.Dequeue());
        }

        return [..result];
    }
}
