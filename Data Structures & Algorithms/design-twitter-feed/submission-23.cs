public class Twitter {
    private class Tweet {
        public int Id;
        public int Timestamp;
        public Tweet Next;

        public Tweet(int id, int timestamp, Tweet next) {
            this.Id = id;
            this.Timestamp = timestamp;
            this.Next = next;
        }
    }

    private int timestamp;
    private Dictionary<int, HashSet<int>> map;
    private Dictionary<int, Tweet> tweets;

    public Twitter() {
      timestamp = 0;
      map = new();
      tweets = new();
    }
    
    public void PostTweet(int userId, int tweetId) {
        var next = tweets.GetValueOrDefault(userId);
        timestamp++;
        tweets[userId] = new Tweet(tweetId, timestamp, next);
    }
    
    public List<int> GetNewsFeed(int userId) {
        HashSet<int> following = map.GetValueOrDefault(userId, new HashSet<int>());
        following.Add(userId);

        PriorityQueue<Tweet, int> pq = new();
        foreach (int followingUserId in following) {
            var post = tweets.GetValueOrDefault(followingUserId);
            if (post is not null) {
                pq.Enqueue(post, -post.Timestamp);
            }
        }

        List<int> result = new();
        while (pq.Count > 0 && result.Count < 10) {
            var tweet = pq.Dequeue();
            result.Add(tweet.Id);

            if (tweet.Next is not null) {
                pq.Enqueue(tweet.Next, -tweet.Next.Timestamp);
            }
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
        var alreadyFollowing = map[followerId];
        if (alreadyFollowing is null || !alreadyFollowing.Contains(followeeId)) return;
        alreadyFollowing.Remove(followeeId);
    }
}
