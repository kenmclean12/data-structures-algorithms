public class Solution {
    public double FindMedianSortedArrays(int[] nums1, int[] nums2) {
        int[] merged = [..nums1, ..nums2];
        Array.Sort(merged);
        int mid = merged.Length / 2;

        if (merged.Length % 2 == 0) {
            return (merged[mid - 1] + merged[mid]) / 2.0;
        }

        return merged[mid];
    }
}
