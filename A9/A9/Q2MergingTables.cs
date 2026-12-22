using System;
using TestCommon;

namespace A9
{
    public class Q2MergingTables : Processor
    {
        public Q2MergingTables(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long[], long[], long[], long[]>)Solve);

        public long[] Solve(long[] tableSizes, long[] targetTables, long[] sourceTables)
        {
            int n = tableSizes.Length;
            int[] parent = new int[n];
            int[] rank = new int[n];
            long[] sizes = new long[n];
            long maxSize = 0;

            for (int i = 0; i < n; i++)
            {
                parent[i] = i;
                sizes[i] = tableSizes[i];
                if (sizes[i] > maxSize) maxSize = sizes[i];
            }

            int m = targetTables.Length;
            long[] result = new long[m];
            for (int i = 0; i < m; i++)
            {
                int dst = Find(parent, (int)targetTables[i] - 1);
                int src = Find(parent, (int)sourceTables[i] - 1);
                if (dst != src)
                {
                    if (rank[dst] < rank[src]) (dst, src) = (src, dst);
                    parent[src] = dst;
                    sizes[dst] += sizes[src];
                    sizes[src] = 0;
                    if (rank[dst] == rank[src]) rank[dst]++;
                    if (sizes[dst] > maxSize) maxSize = sizes[dst];
                }
                result[i] = maxSize;
            }
            return result;
        }

        private static int Find(int[] parent, int x)
        {
            while (parent[x] != x)
            {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        }
    }
}
