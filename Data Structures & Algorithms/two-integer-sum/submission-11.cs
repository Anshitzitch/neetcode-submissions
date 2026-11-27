public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        int[] newArr = [];
        for(int index = 0; index < nums.Length; index++)
        {
            for(int jdex = index+1; jdex < nums.Length; jdex++)
            {
                if((nums[index]+nums[jdex]) == target)
                {
                    return[index, jdex];
                }  
            }
        }
        return newArr;
    }
}
