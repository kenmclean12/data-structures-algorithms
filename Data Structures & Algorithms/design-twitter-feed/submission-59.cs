public class Twitter {
    private class Tweet {
        public int id;
        public int timestamp;
        public Tweet? next;

        public Tweet(int id, int timestamp, Tweet? next) {
            this.id = id;
            this.timestamp = timestamp;
            this.next = next;
        }
    }

    private int timestamp;
    private Dictionary<int, HashSet<int>> followingMap;
    private Dictionary<int, Tweet> tweets;

    public Twitter() {
        this.timestamp = 0;
        this.followingMap = new();
        this.tweets = new();
    }
    
    public void PostTweet(int userId, int tweetId) {
        Tweet? next = tweets.GetValueOrDefault(userId);
        timestamp++;
        tweets[userId] = new Tweet(tweetId, timestamp, next);
    }

    public List<int> GetNewsFeed(int userId) {
        HashSet<int> followingIds = followingMap.GetValueOrDefault(userId, new HashSet<int>());
        PriorityQueue<Tweet, int> pq = new();
        followingIds.Add(userId);
        foreach (int followingId in followingIds) {
            Tweet? tweet = tweets.GetValueOrDefault(followingId);
            if (tweet is not null) pq.Enqueue(tweet, -tweet.timestamp);
        }

        List<int> result = new();
        while (pq.Count > 0 && result.Count < 10) {
            Tweet tweet = pq.Dequeue();
            result.Add(tweet.id);
            if (tweet.next is not null) {
                pq.Enqueue(tweet.next, -tweet.next.timestamp);
            }
        }

        return result;
    }
    
    public void Follow(int followerId, int followeeId) {
        if (!followingMap.ContainsKey(followerId)) followingMap[followerId] = new HashSet<int>();
        if (followerId != followeeId) followingMap[followerId].Add(followeeId);
    }
    
    public void Unfollow(int followerId, int followeeId) {
       if (!followingMap.ContainsKey(followerId)) return;
       followingMap[followerId].Remove(followeeId);
    }
}
