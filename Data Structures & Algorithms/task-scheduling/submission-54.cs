public class Solution {
    public int LeastInterval(char[] tasks, int n) {
        Dictionary<char, int> map = new();
        foreach (char task in tasks) map[task] = map.GetValueOrDefault(task) + 1;

        PriorityQueue<char, int> pq = new();
        foreach (var (val, freq) in map) pq.Enqueue(val, -freq);

        Queue<(char val, int newFreq, int availableAtCount)> cooldown = new();
        int count = 0;

        while (pq.Count > 0 || cooldown.Count > 0) {
            count++;
            while (cooldown.Count > 0 && cooldown.Peek().availableAtCount <= count) {
                var cdItem = cooldown.Dequeue();
                pq.Enqueue(cdItem.val, -cdItem.newFreq);
            }

            if (pq.Count > 0) {
                char val = pq.Dequeue();
                int newFreq = map[val] - 1;
                map[val] = newFreq;

                if (newFreq > 0) cooldown.Enqueue((val, newFreq, count + n + 1));
            }
        }

        return count;
    }
}
