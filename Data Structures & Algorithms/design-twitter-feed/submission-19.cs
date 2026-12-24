public class Twitter {
    private int timestamp;
    private Dictionary<int, HashSet<int>> map;
    private Dictionary<int, (int userId, int timestamp)> tweets;

    public Twitter() {
      timestamp = 0;
      map = new();
      tweets = new();
    }
    
    public void PostTweet(int userId, int tweetId) {
        timestamp++;
        tweets[tweetId] = (userId, timestamp);
    }
    
    public List<int> GetNewsFeed(int userId) {
        HashSet<int> following = new();
        if (map.ContainsKey(userId)) {
            following = map[userId];
        }

        PriorityQueue<int, int> pq = new();
        foreach (var (tweetId, info) in tweets) {
            if (following.Contains(info.userId) || userId == info.userId) {
                pq.Enqueue(tweetId, -info.timestamp);
            }
        }

        List<int> result = new();
        while (pq.Count > 0) {
            result.Add(pq.Dequeue());
            if (result.Count == 10) break;
        }

        return result;
    }
    
    public void Follow(int followerId, int followeeId) {
        if (!map.ContainsKey(followerId)) map[followerId] = new HashSet<int>();

        var alreadyFollowing = map[followerId];
        if (alreadyFollowing.Contains(followeeId) || followeeId == followerId) return;

        alreadyFollowing.Add(followeeId);
    }
    
    public void Unfollow(int followerId, int followeeId) {
        if (!map.ContainsKey(followerId)) map[followerId] = new HashSet<int>();

        var alreadyFollowing = map[followerId];
        if (!alreadyFollowing.Contains(followeeId)) return;

        alreadyFollowing.Remove(followeeId);
    }
}
