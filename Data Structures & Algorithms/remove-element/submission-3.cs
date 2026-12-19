public class Solution {
    public int RemoveElement(int[] nums, int val) {
        int count = 0;

        int noUse = nums.Length;

        for (int index = 0; index < noUse; index++) {
            if (nums[index] == val && index < noUse) {
                nums[index] = nums[noUse-1];
                noUse--;

                index--;
            }
        }

        return noUse;
    }
}