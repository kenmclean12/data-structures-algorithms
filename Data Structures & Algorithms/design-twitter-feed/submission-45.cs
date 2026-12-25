public class Twitter {
    private class Tweet {
        public int id;
        public int timestamp;
        public Tweet next;

        public Tweet(int id, int timestamp, Tweet next) {
            this.id = id;
            this.timestamp = timestamp;
            this.next = next;
        }
    }

    int timestamp;
    Dictionary<int, HashSet<int>> followingMap;
    Dictionary<int, Tweet> tweets;

    public Twitter() {
      this.timestamp = 0;
      this.followingMap = new();
      this.tweets = new();
    }
    
    public void PostTweet(int userId, int tweetId) {
       var next = tweets.GetValueOrDefault(userId);
       timestamp++;
       tweets[userId] = new Tweet(tweetId, timestamp, next);
    }
    
    public List<int> GetNewsFeed(int userId) {
      var following = followingMap.GetValueOrDefault(userId, new HashSet<int>());
      following.Add(userId);
      PriorityQueue<Tweet, int> pq = new();
      foreach (int followingUserId in following) {
         var tweet = tweets.GetValueOrDefault(followingUserId);
         if (tweet is not null) pq.Enqueue(tweet, -tweet.timestamp);
      }
      
      List<int> feed = new();
      while (pq.Count > 0 && feed.Count < 10) {
         var tweet = pq.Dequeue();
         feed.Add(tweet.id);
         if (tweet.next is not null) {
            pq.Enqueue(tweet.next, -tweet.next.timestamp);
         }
      }

      return feed;
    }
    
    public void Follow(int followerId, int followeeId) {
        if (!followingMap.ContainsKey(followerId)) followingMap[followerId] = new HashSet<int>();
        if (followerId != followeeId && !followingMap[followerId].Contains(followeeId)) followingMap[followerId].Add(followeeId);
    }
    
    public void Unfollow(int followerId, int followeeId) {
       if (!followingMap.ContainsKey(followerId) || !followingMap[followerId].Contains(followeeId)) return;
       followingMap[followerId].Remove(followeeId);
    }
}
