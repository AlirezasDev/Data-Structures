using System;
using TestCommon;

namespace A6
{
    public class Q1MoneyChange : Processor
    {
        public Q1MoneyChange(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long>)Solve);

        private static readonly int[] Coins = { 1, 3, 4 };

        public long Solve(long n)
        {
            int target = (int)n;
            int[] dp = new int[target + 1];
            for (int i = 1; i <= target; i++)
            {
                int best = int.MaxValue;
                foreach (int c in Coins)
                {
                    if (i >= c && dp[i - c] + 1 < best)
                        best = dp[i - c] + 1;
                }
                dp[i] = best;
            }
            return dp[target];
        }
    }
}
