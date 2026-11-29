public class Solution
{
    public bool IsValid(string s)
    {
        Stack<char> newS = [];

        foreach (char S in s)
        {
            if (S == '(' || S == '{' || S == '[')
            {
                newS.Push(S);
            }
            else
            {
                if (!newS.TryPop(out char a))
                {
                    return false;
                }

                if ((S == ')' && a != '(') ||
                    (S == '}' && a != '{') ||
                    (S == ']' && a != '['))
                {
                    return false;
                }
            }
        }

        return newS.Count == 0;
    }
}