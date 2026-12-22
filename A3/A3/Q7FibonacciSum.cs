using System;
using TestCommon;

namespace A3
{
    public class Q7FibonacciSum : Processor
    {
        public Q7FibonacciSum(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long>)Solve);

        public long Solve(long n)
        {
            long target = (n + 2) % 60;
            long f = FibMod10(target);
            return (f + 9) % 10;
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
