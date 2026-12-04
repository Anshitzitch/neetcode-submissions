public class Solution {
    public int LongestConsecutive(int[] nums) {
        SortedSet<int> set = new(nums);
        int longest = 0;

        foreach (int num in set) {
            // Only start counting if 'num' is the start of a sequence
            if (!set.Contains(num - 1)) {
                int currentNum = num;
                int currentStreak = 1;

                while (set.Contains(currentNum + 1)) {
                    currentNum++;
                    currentStreak++;
                }

                if (currentStreak > longest) {
                    longest = currentStreak;
                }
            }
        }

        return longest;
    }
}

