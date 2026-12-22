using System;
using System.Linq;
using TestCommon;

namespace A4
{
    public class Q2MaximizingLoot : Processor
    {
        public Q2MaximizingLoot(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long[], long[], long>)Solve);

        public virtual long Solve(long capacity, long[] weights, long[] values)
        {
            var items = Enumerable.Range(0, weights.Length)
                .Select(i => new { Weight = weights[i], Value = values[i], Ratio = (double)values[i] / weights[i] })
                .OrderByDescending(item => item.Ratio);

            double total = 0.0;
            long remaining = capacity;
            foreach (var item in items)
            {
                if (remaining <= 0) break;
                long take = Math.Min(remaining, item.Weight);
                total += take * item.Ratio;
                remaining -= take;
            }
            return (long)total;
        }

        public override Action<string, string> Verifier { get; set; } =
            TestTools.ApproximateLongVerifier;
    }
}
