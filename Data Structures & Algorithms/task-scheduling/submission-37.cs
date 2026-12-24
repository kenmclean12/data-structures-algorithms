public class Solution {
    public int LeastInterval(char[] tasks, int n) {
        Dictionary<char, int> map = new();
        foreach (char val in tasks) map[val] = map.GetValueOrDefault(val) + 1;

        PriorityQueue<char, int> pq = new();
        foreach (var (val, freq) in map) pq.Enqueue(val, -freq);

        Queue<(char val, int newFreq, int goodAtCount)> cooldown = new();
        int count = 0;

        while (pq.Count > 0 || cooldown.Count > 0) {
            count++;
            while (cooldown.Count > 0 && cooldown.Peek().goodAtCount <= count) {
                var cdItem = cooldown.Dequeue();
                pq.Enqueue(cdItem.val, -cdItem.newFreq);
            }

            if (pq.Count > 0) {
                char mostFreq = pq.Dequeue();
                int newFreq = map[mostFreq] - 1;
                map[mostFreq] = newFreq;

                if (newFreq > 0) cooldown.Enqueue((mostFreq, newFreq, count + n + 1));
            }
        }

        return count;
    }
}
