public class Solution {
    public int LongestConsecutive(int[] nums) {
        HashSet<int> seen = new HashSet<int>();
        int longest = 0;

        for (int i = 0; i < nums.Length; i++) {
            seen.Add(nums[i]);
        }

        foreach (int n in seen) {
            if (!seen.Contains(n - 1)) {
                int length = 1;
                while (seen.Contains(n + length)) {
                    length++;
                }

                longest = Math.Max(longest, length);
            }
        }
        return longest;
    }
}
