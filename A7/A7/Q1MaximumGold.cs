using System;
using TestCommon;

namespace A7
{
    public class Q1MaximumGold : Processor
    {
        public Q1MaximumGold(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long[], long>)Solve);

        public long Solve(long W, long[] goldBars)
        {
            int cap = (int)W;
            long[] dp = new long[cap + 1];
            foreach (long bar in goldBars)
            {
                int w = (int)bar;
                if (w > cap) continue;
                for (int c = cap; c >= w; c--)
                {
                    long candidate = dp[c - w] + w;
                    if (candidate > dp[c]) dp[c] = candidate;
                }
            }
            return dp[cap];
        }
    }
}
