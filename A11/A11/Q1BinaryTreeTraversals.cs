using System;
using System.Collections.Generic;
using TestCommon;

namespace A11
{
    public class Q1BinaryTreeTraversals : Processor
    {
        public Q1BinaryTreeTraversals(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long[][], long[][]>)Solve);

        public long[][] Solve(long[][] nodes)
        {
            int n = nodes.Length;
            return new long[][]
            {
                InOrder(nodes, n),
                PreOrder(nodes, n),
                PostOrder(nodes, n)
            };
        }

        private static long[] InOrder(long[][] nodes, int n)
        {
            long[] result = new long[n];
            int idx = 0;
            var stack = new Stack<int>();
            int cur = 0;
            while (cur != -1 || stack.Count > 0)
            {
                while (cur != -1)
                {
                    stack.Push(cur);
                    cur = (int)nodes[cur][1];
                }
                cur = stack.Pop();
                result[idx++] = nodes[cur][0];
                cur = (int)nodes[cur][2];
            }
            return result;
        }

        private static long[] PreOrder(long[][] nodes, int n)
        {
            long[] result = new long[n];
            int idx = 0;
            var stack = new Stack<int>();
            stack.Push(0);
            while (stack.Count > 0)
            {
                int cur = stack.Pop();
                result[idx++] = nodes[cur][0];
                int right = (int)nodes[cur][2];
                int left = (int)nodes[cur][1];
                if (right != -1) stack.Push(right);
                if (left != -1) stack.Push(left);
            }
            return result;
        }

        private static long[] PostOrder(long[][] nodes, int n)
        {
            long[] result = new long[n];
            int idx = n - 1;
            var stack = new Stack<int>();
            stack.Push(0);
            while (stack.Count > 0)
            {
                int cur = stack.Pop();
                result[idx--] = nodes[cur][0];
                int left = (int)nodes[cur][1];
                int right = (int)nodes[cur][2];
                if (left != -1) stack.Push(left);
                if (right != -1) stack.Push(right);
            }
            return result;
        }
    }
}
