public class Solution {
    public int LongestConsecutive(int[] nums) {
        HashSet<int> seen = new HashSet<int>();

        for (int i = 0; i < nums.Length; i++) {
            seen.Add(nums[i]);
        }

        int longest = 0;

        foreach (int n in nums) {
            if (seen.Contains(n-1)) continue;
            int counter = 0;
            while (seen.Contains(n+counter)) {
                counter++;
            }
            longest = Math.Max(longest, counter);
        }
        return longest;
    }
}
