using System;
using System.Collections.Generic;
using TestCommon;

namespace A6
{
    public class Q2PrimitiveCalculator : Processor
    {
        public Q2PrimitiveCalculator(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long[]>)Solve);

        public long[] Solve(long n)
        {
            int target = (int)n;
            int[] dp = new int[target + 1];
            int[] prev = new int[target + 1];
            for (int i = 2; i <= target; i++)
            {
                dp[i] = dp[i - 1] + 1;
                prev[i] = i - 1;
                if (i % 2 == 0 && dp[i / 2] + 1 <= dp[i])
                {
                    dp[i] = dp[i / 2] + 1;
                    prev[i] = i / 2;
                }
                if (i % 3 == 0 && dp[i / 3] + 1 <= dp[i])
                {
                    dp[i] = dp[i / 3] + 1;
                    prev[i] = i / 3;
                }
            }

            var path = new List<long>();
            for (int cur = target; cur > 0; cur = prev[cur])
            {
                path.Add(cur);
            }
            path.Reverse();
            return path.ToArray();
        }
    }
}
