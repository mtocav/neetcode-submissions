public class Solution {
    public int Trap(int[] height) {
        int l = 0;
        int r = height.Length - 1;
        int leftTallest = height[l];
        int rightTallest = height[r];
        int totalWater = 0;

        while (l < r) {
            if (leftTallest < rightTallest) {
                l++;
                if (leftTallest < height[l]) {
                    leftTallest = height[l];
                }
                totalWater += leftTallest - height[l];
            }
            else {
                r--;
                if (rightTallest < height[r]) {
                    rightTallest = height[r];
                }
                totalWater += rightTallest - height[r];
            }
        }

        return totalWater;
    }
}
