public class Solution {
    public int LeastInterval(char[] tasks, int n) {
        Dictionary<char, int> map = new();
        foreach (char task in tasks) map[task] = map.GetValueOrDefault(task) + 1;

        PriorityQueue<char, int> pq = new();
        foreach (var (task, freq) in map) pq.Enqueue(task, -freq);

        Queue<(char val, int newFreq, int validAtCount)> delay = new();

        int count = 0;
        while (pq.Count > 0 || delay.Count > 0) {
            count++;
            while (delay.Count > 0 && delay.Peek().validAtCount <= count) {
                var val = delay.Dequeue();
                pq.Enqueue(val.val, -val.newFreq);
            }

            if (pq.Count > 0) {
                char val = pq.Dequeue();
                int newFreq = map[val] - 1;
                map[val] = newFreq;

                if (newFreq > 0) delay.Enqueue((val, newFreq, count + n + 1));
            }
        }

        return count;
    }
}
