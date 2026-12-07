public class Solution {
    public void Rotate(int[] nums, int k) 
    {
        int n = nums.Length;
        // Handle cases where k is larger than the array length
        k = k % n; 
        
        if (k == 0 || n <= 1) return;

        // 1. Reverse the entire array
        Reverse(nums, 0, n - 1);
        
        // 2. Reverse the first k elements
        Reverse(nums, 0, k - 1);
        
        // 3. Reverse the remaining elements
        Reverse(nums, k, n - 1);
    }

    private void Reverse(int[] nums, int start, int end) 
    {
        while (start < end) 
        {
            int temp = nums[start];
            nums[start] = nums[end];
            nums[end] = temp;
            start++;
            end--;
        }
    }
}
