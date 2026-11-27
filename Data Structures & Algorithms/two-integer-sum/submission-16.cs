public class Solution
{
    public int[] TwoSum(int[] nums, int target)
    {
        Dictionary<int, int> seen = [];

        for (int index = 0; index < nums.Length; index++)
        {
            int complement = target - nums[index];

            if (seen.ContainsKey(complement))
            {
                return [seen[complement], index];
            }

            seen[nums[index]] = index;
        }

        return [];
    }
}
