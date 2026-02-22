using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValidParentheses
{
    internal class Program
    {
        static void Main(string[] args)
        {
            validBrackets obj = new validBrackets();

            Console.WriteLine(obj.IsValid("([)]"));

            Console.Read();
        }
    }
}
