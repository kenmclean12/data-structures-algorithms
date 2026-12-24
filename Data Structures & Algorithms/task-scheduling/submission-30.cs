public class Solution {
    public int LeastInterval(char[] tasks, int n) {
        Dictionary<char, int> freqMap = new();
        foreach (char task in tasks) {
            freqMap[task] = freqMap.GetValueOrDefault(task) + 1;
        }

        PriorityQueue<char, int> pq = new();
        foreach (var (val, freq) in freqMap) pq.Enqueue(val, -freq);

        Queue<(char val, int remaining, int goodAtCount)> cooldown = new();

        int count = 0;
        while (pq.Count > 0 || cooldown.Count > 0) {
            count++;
            while (cooldown.Count > 0 && cooldown.Peek().goodAtCount <= count) {
                var cdItem = cooldown.Dequeue();
                pq.Enqueue(cdItem.val, -cdItem.remaining);
            }

            if (pq.Count > 0) {
                var mostFreq = pq.Dequeue();
                var newFreq = freqMap[mostFreq] - 1;
                freqMap[mostFreq] = newFreq;

                if (newFreq > 0) {
                   cooldown.Enqueue((mostFreq, newFreq, count + n + 1));
                }
            }
        }

        return count;
    }
}
