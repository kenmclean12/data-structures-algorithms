public class Solution {
    public int LeastInterval(char[] tasks, int n) {
        Dictionary<char, int> map = new();
        foreach (char task in tasks) {
            if (!map.ContainsKey(task)) {
                map[task] = 1;
            } else {
                map[task]++;
            }
        }

        PriorityQueue<char, int> pq = new();
        foreach (var (val, freq) in map) pq.Enqueue(val, -freq);

        Queue<(char val, int freq, int availableAt)> cooldown = new();

        int cycles = 0;
        while (pq.Count > 0 || cooldown.Count > 0) {
            cycles++;
            
            while (cooldown.Count > 0 && cooldown.Peek().availableAt <= cycles) {
                var item = cooldown.Dequeue();
                pq.Enqueue(item.val, -item.freq);
            }

            if (pq.Count > 0) {
                char task = pq.Dequeue();
                int remaining = map[task] - 1;
                map[task] = remaining;

                if (remaining > 0) {
                    cooldown.Enqueue((task, remaining, cycles + n + 1));
                }
            }
        }

        return cycles;
    }
}
