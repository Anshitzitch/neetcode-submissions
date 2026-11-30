public class Solution {
    public bool IsValid(string s) {
        Stack<char> newStack = [];

        for (int index = 0; index < s.Length; index++) 
        {
            if(s[index] == '{' || 
            s[index] == '[' || 
            s[index] == '(')
            {
                newStack.Push(s[index]);
            }
            else
            {
                if (newStack.Count == 0){return false;}
                if(s[index] == '}' && newStack.Peek() == '{' ||
                s[index] == ']' && newStack.Peek() == '[' ||
                s[index] == ')' && newStack.Peek() == '(')
                {
                    newStack.Pop();
                }
                else{
                    return false;
                }
            }
            
        }
        return newStack.Count == 0;
    }
}
