public class Solution {
    public bool IsValid(string s) {
        Stack<char> storedChars = new Stack<char>();
        Dictionary<char, char> closeToOpen = new Dictionary<char, char> {
            { ')', '(' },
            { ']', '[' },
            { '}', '{' }
        };

        foreach (char c in s) {
            if (closeToOpen.ContainsKey(c)) {
                if (storedChars.Count > 0 && storedChars.Peek() == closeToOpen[c]) {
                    storedChars.Pop();
                } else {
                    return false;
                }
            }
            else {
                storedChars.Push(c);
            }
        }
        return storedChars.Count == 0;
    }
}
