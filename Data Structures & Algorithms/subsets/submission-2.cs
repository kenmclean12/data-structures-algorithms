public class Solution {
    public List<List<int>> Subsets(int[] nums) {
        List<List<int>> result = new();
        List<int> current = new();

        Backtrack(0);

        return result;

        void Backtrack(int index) {
            if (index == nums.Length) {
                result.Add(new List<int>(current));
                return;
            }

            //include current number
            current.Add(nums[index]);
            Backtrack(index + 1);

            //dont include current number
            current.RemoveAt(current.Count - 1);
            Backtrack(index + 1);
        }
    }
}
