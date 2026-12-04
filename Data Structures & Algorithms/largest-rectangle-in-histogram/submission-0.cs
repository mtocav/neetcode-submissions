public class Solution {
    public int LargestRectangleArea(int[] heights) {
        Stack<int> stack = new Stack<int>();
        int maxArea = 0;

        for (int i = 0; i <= heights.Length; i++) {
            int h = i < heights.Length ? heights[i] : 0;
            while (stack.Count > 0 && h < heights[stack.Peek()]) {
                int idx = stack.Pop();
                int right = i;
                int left = stack.Count > 0 ? stack.Peek() : -1;
                int width = right - left - 1;
                maxArea = Math.Max(maxArea, heights[idx] * width);
            }
            stack.Push(i);
        }
        return maxArea;
    }
}
