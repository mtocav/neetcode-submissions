public class Solution {
    public int CarFleet(int target, int[] position, int[] speed) {
        int[][] pairs = new int[position.Length][];

        for (int i = 0; i < position.Length; i++)
        {
            pairs[i] = new int[] { position[i], speed[i] };
        }

        Array.Sort(pairs, (a, b) => b[0].CompareTo(a[0]));
        Stack<double> stack = new Stack<double>();

        foreach (var c in pairs) {
            double time = (double)(target - c[0]) / c[1];

            if (stack.Count == 0 || time > stack.Peek()) {
                stack.Push(time);
            }
        }
        return stack.Count;
    }
}
