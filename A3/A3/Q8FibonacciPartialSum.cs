using System;
using TestCommon;

namespace A3
{
    public class Q8FibonacciPartialSum : Processor
    {
        public Q8FibonacciPartialSum(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long, long>)Solve);

        public long Solve(long a, long b)
        {
            long lo = Math.Min(a, b);
            long hi = Math.Max(a, b);
            long sumHi = (FibMod10((hi + 2) % 60) + 9) % 10;
            long sumLo = lo == 0 ? 0 : (FibMod10((lo + 1) % 60) + 9) % 10;
            return (sumHi - sumLo + 10) % 10;
        }

        private static long FibMod10(long k)
        {
            if (k <= 1) return k;
            long prev = 0, curr = 1;
            for (long i = 2; i <= k; i++)
            {
                long next = (prev + curr) % 10;
                prev = curr;
                curr = next;
            }
            return curr;
        }
    }
}
