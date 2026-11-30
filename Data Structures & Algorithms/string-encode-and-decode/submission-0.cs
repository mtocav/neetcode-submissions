public class Solution {

    public string Encode(IList<string> strs) {
        StringBuilder sb = new StringBuilder();

        // Apply the same encoding to every string in strs
        foreach (string str in strs) {
            sb.Append(str.Length).Append("#").Append(str);
        }

        return sb.ToString();
    }

    public List<string> Decode(string s) {
        List<string> res = new List<string>();

        // 'i' always points at the first digit of the next package
        int i = 0;


        while (i < s.Length) {
            int j = i;
            // j scouts ahead to the marker; needed because the length can be more than one digit
            while (s[j] != '#') {
                j++;
            }
            // once j is on # everything between i and j is digits, n is the length
            // "12" gives 2, "4" 1, etc.
            int n = Int32.Parse(s.Substring(i, j-i));
            
            // the content starts one pos after j so j+1 and is n characters long
            res.Add(s.Substring(j+1, n));

            // progress the loop. Package occupied the digits from i to j, the marker (j) 
            // and the content that was n long.
            // So the next package starts at j + 1 + n
            i = j + 1 + n;
        }
        return res;
   }
}
