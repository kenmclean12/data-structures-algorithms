public class Solution {
    public int LeastInterval(char[] tasks, int n) {
        Dictionary<char, int> map = new();
        foreach (char task in tasks) map[task] = map.GetValueOrDefault(task) + 1;

        PriorityQueue<char, int> pq = new();
        foreach (var (val, freq) in map) pq.Enqueue(val, -freq);

        Queue<(char val, int newFreq, int canResumeCount)> delay = new();

        int count = 0;
        while (pq.Count > 0 || delay.Count > 0) {
            count++;
            while (delay.Count > 0 && delay.Peek().canResumeCount <= count) {
                var delayVal = delay.Dequeue();
                pq.Enqueue(delayVal.val, -delayVal.newFreq);
            }

            if (pq.Count > 0) {
                var pqVal = pq.Dequeue();
                var newFreq = map[pqVal] - 1;
                map[pqVal] = newFreq;

                if (newFreq > 0) delay.Enqueue((pqVal, newFreq, count + n + 1));
            }
        }

        return count;
    }
}
