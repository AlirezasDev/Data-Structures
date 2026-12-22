using System;
using TestCommon;

namespace A6
{
    public class Q5LCSOfThree : Processor
    {
        public Q5LCSOfThree(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long[], long[], long[], long>)Solve);

        public long Solve(long[] seq1, long[] seq2, long[] seq3)
        {
            int n = seq1.Length;
            int m = seq2.Length;
            int l = seq3.Length;
            int[,,] dp = new int[n + 1, m + 1, l + 1];
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= m; j++)
                {
                    for (int k = 1; k <= l; k++)
                    {
                        if (seq1[i - 1] == seq2[j - 1] && seq2[j - 1] == seq3[k - 1])
                        {
                            dp[i, j, k] = dp[i - 1, j - 1, k - 1] + 1;
                        }
                        else
                        {
                            int best = dp[i - 1, j, k];
                            if (dp[i, j - 1, k] > best) best = dp[i, j - 1, k];
                            if (dp[i, j, k - 1] > best) best = dp[i, j, k - 1];
                            dp[i, j, k] = best;
                        }
                    }
                }
            }
            return dp[n, m, l];
        }
    }
}
