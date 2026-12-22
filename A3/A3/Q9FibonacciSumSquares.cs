using System;
using TestCommon;

namespace A3
{
    public class Q9FibonacciSumSquares : Processor
    {
        public Q9FibonacciSumSquares(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long>)Solve);

        public long Solve(long n)
        {
            long fn = FibMod10(n % 60);
            long fn1 = FibMod10((n + 1) % 60);
            return (fn * fn1) % 10;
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
