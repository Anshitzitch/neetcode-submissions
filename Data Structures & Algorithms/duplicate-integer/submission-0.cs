public class Solution {
    public bool hasDuplicate(int[] nums)
    {
        bool target = false;

        for (int index = 0; index < nums.Length; index++)
        {
            for(int innIndex = index + 1; innIndex < nums.Length; innIndex++)
            {
                if (nums[index] == nums[innIndex])
                {
                    target = true;
                    break;
                }
            }
        }
        return target;
    }
}