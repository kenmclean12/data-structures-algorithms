public class Solution {
    public int[][] KClosest(int[][] points, int k) {
       PriorityQueue<int[], int> pq = new();
       foreach (int[] point in points) {
          int x = point[0];
          int y = point[1];
          int dist = (x * x) + (y * y);
          pq.Enqueue(point, dist);
       }

       List<int[]> list = new();
       while (list.Count < k) {
          var point = pq.Dequeue();
          list.Add(point);
       }

       return [..list];
    }
}
