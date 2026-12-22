using System;
using System.Linq;
using TestCommon;

namespace A7
{
    public class Q2PartitioningSouvenirs : Processor
    {
        public Q2PartitioningSouvenirs(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long[], long>)Solve);

        public long Solve(long souvenirsCount, long[] souvenirs)
        {
            if (souvenirsCount < 3) return 0;
            long total = souvenirs.Sum();
            if (total % 3 != 0) return 0;
            int target = (int)(total / 3);
            if (souvenirs.Any(v => v > target)) return 0;

            bool[,] dp = new bool[target + 1, target + 1];
            dp[0, 0] = true;

            foreach (long item in souvenirs)
            {
                int val = (int)item;
                for (int s1 = target; s1 >= 0; s1--)
                {
                    for (int s2 = target; s2 >= 0; s2--)
                    {
                        if (!dp[s1, s2]) continue;
                        if (s1 + val <= target) dp[s1 + val, s2] = true;
                        if (s2 + val <= target) dp[s1, s2 + val] = true;
                    }
                }
            }
            return dp[target, target] ? 1 : 0;
        }
    }
}
