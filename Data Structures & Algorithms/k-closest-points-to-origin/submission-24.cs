public class Solution {
    public int[][] KClosest(int[][] points, int k) {
       PriorityQueue<int[], int> pq = new();
       foreach (int[] point in points) {
          int x = point[0];
          int y = point[1];
          pq.Enqueue(point, ((x * x) + (y * y)));
       }

       List<int[]> list = new();
       while (pq.Count > 0 && list.Count < k) {
          var point = pq.Dequeue();
          list.Add(point);
       }

       return [..list];
    }
}
