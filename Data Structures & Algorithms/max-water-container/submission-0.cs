public class Solution {
    public int MaxArea(int[] heights) {
        int biggestArea = 0;
        int left = 0;
        int right = heights.Length - 1;

        while (left < right) {

            int width = right - left;
            int height = Math.Min(heights[left], heights[right]);
            
            biggestArea = Math.Max(biggestArea, width * height);

            if (heights[left] < heights[right]) {
                left++;
            }
            else {
                right--;
            }
        }
        return biggestArea;
    }
}
