using System;
using System.Collections.Generic;
using TestCommon;

namespace A8
{
    public class Q1CheckBrackets : Processor
    {
        public Q1CheckBrackets(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<string, long>)Solve);

        public long Solve(string str)
        {
            var stack = new Stack<(char Ch, int Pos)>();
            for (int i = 0; i < str.Length; i++)
            {
                char ch = str[i];
                if (ch == '(' || ch == '[' || ch == '{')
                {
                    stack.Push((ch, i + 1));
                }
                else if (ch == ')' || ch == ']' || ch == '}')
                {
                    if (stack.Count == 0) return i + 1;
                    var top = stack.Pop();
                    if ((ch == ')' && top.Ch != '(') ||
                        (ch == ']' && top.Ch != '[') ||
                        (ch == '}' && top.Ch != '{'))
                    {
                        return i + 1;
                    }
                }
            }
            if (stack.Count > 0)
            {
                int firstUnmatched = 0;
                while (stack.Count > 0)
                    firstUnmatched = stack.Pop().Pos;
                return firstUnmatched;
            }
            return -1;
        }
    }
}
