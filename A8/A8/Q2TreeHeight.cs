using System;
using System.Collections.Generic;
using TestCommon;

namespace A8
{
    public class Q2TreeHeight : Processor
    {
        public Q2TreeHeight(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long[], long>)Solve);

        public long Solve(long nodeCount, long[] tree)
        {
            int n = (int)nodeCount;
            var children = new List<int>[n];
            for (int i = 0; i < n; i++) children[i] = new List<int>();

            int root = -1;
            for (int i = 0; i < n; i++)
            {
                if (tree[i] == -1) root = i;
                else children[tree[i]].Add(i);
            }

            var queue = new Queue<(int Node, int Depth)>();
            queue.Enqueue((root, 1));
            int maxHeight = 0;
            while (queue.Count > 0)
            {
                var (node, depth) = queue.Dequeue();
                if (depth > maxHeight) maxHeight = depth;
                foreach (int child in children[node])
                    queue.Enqueue((child, depth + 1));
            }
            return maxHeight;
        }
    }
}
