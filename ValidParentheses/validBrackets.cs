using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValidParentheses
{
    internal class validBrackets
    {
        public bool IsValid(string s)
        {
            
            Stack<char> brackets = new Stack<char>();

            for (int i = 0; i < s.Length; i++)
            {
                if (s[i]=='('|| s[i] == '{' || s[i] == '[') {
                    brackets.Push(s[i]);
                }
                else
                {
                    if (brackets.Count<=0) {
                        return false;
                    }

                    char tempc = brackets.Pop();
                    if(tempc=='(' && s[i] == ')')
                    {
                        continue;
                    }
                    else if (tempc == '{' && s[i] == '}')
                    {
                        continue;
                    }
                    else if (tempc == '[' && s[i] == ']')
                    {
                        continue;
                    }
                    else
                    {
                        return false;
                    }
                }                        
            }
            if (brackets.Count > 0) { return false; }
            return true;
        }
    }
}
