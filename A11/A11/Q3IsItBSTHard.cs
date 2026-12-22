using System;
using System.Collections.Generic;
using TestCommon;

namespace A11
{
    public class Q3IsItBSTHard : Processor
    {
        public Q3IsItBSTHard(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long[][], bool>)Solve);

        public bool Solve(long[][] nodes)
        {
            if (nodes == null || nodes.Length == 0) return true;
            var stack = new Stack<(int Node, long Min, long Max)>();
            stack.Push((0, long.MinValue, long.MaxValue));

            while (stack.Count > 0)
            {
                var (u, minVal, maxVal) = stack.Pop();
                long key = nodes[u][0];
                if (key < minVal || key >= maxVal) return false;
                int left = (int)nodes[u][1];
                int right = (int)nodes[u][2];
                if (left != -1) stack.Push((left, minVal, key));
                if (right != -1) stack.Push((right, key, maxVal));
            }
            return true;
        }
    }
}
