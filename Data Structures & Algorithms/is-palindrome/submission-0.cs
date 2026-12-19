public class Solution
{
    public bool IsPalindrome(string? s)
    {
        if (s == null)
        {
            return false;
        }

        int left = 0;
        int right = s.Length - 1;

        while (left < right)
        {
            if (!char.IsLetterOrDigit(s[left]))
            {
                left++;
                continue;
            }

            if (!char.IsLetterOrDigit(s[right]))
            {
                right--;
                continue;
            }

            if (char.ToUpperInvariant(s[left]) != char.ToUpperInvariant(s[right]))
            {
                return false;
            }

            left++;
            right--;
        }

        return true;
    }
}
