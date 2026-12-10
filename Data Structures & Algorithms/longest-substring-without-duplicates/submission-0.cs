public class Solution {
    public int LengthOfLongestSubstring(string s) {
        HashSet<char> substring = new HashSet<char>();
        int l = 0;
        int longestLength = 0;

        for (int r = 0; r < s.Length; r++) {
            while (substring.Contains(s[r])) {
                substring.Remove(s[l]);
                l++;
            }
            substring.Add(s[r]);
            longestLength = Math.Max(longestLength, r - l + 1);
        }
        return longestLength;
    }
}
