public class Solution {
    public bool hasDuplicate(int[] nums) 
    {
        HashSet<int> dupli = new HashSet<int>();

        foreach(var duplica in nums)
        {
            if(!dupli.Add(duplica))
            {
                return true;
            }
        }
        return false;
    }
}