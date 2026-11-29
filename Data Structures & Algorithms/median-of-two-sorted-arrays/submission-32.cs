public class Solution {
    public double FindMedianSortedArrays(int[] nums1, int[] nums2) {
        int[] merged = nums1.Concat(nums2).OrderBy(x => x).ToArray();
        int mid = merged.Length / 2;

        if (merged.Length % 2 == 0) {
            return (merged[mid - 1] + merged[mid]) / 2.0;
        }

        return merged[mid];
    }
}
