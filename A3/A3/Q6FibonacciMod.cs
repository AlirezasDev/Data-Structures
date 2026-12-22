using System;
using TestCommon;

namespace A3
{
    public class Q6FibonacciMod : Processor
    {
        public Q6FibonacciMod(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long, long>)Solve);

        public long Solve(long n, long m)
        {
            if (m <= 1) return 0;
            long period = PisanoPeriod(m);
            long target = n % period;
            if (target <= 1) return target;
            long prev = 0, curr = 1;
            for (long i = 2; i <= target; i++)
            {
                long next = (prev + curr) % m;
                prev = curr;
                curr = next;
            }
            return curr;
        }

        private static long PisanoPeriod(long m)
        {
            long prev = 0, curr = 1;
            for (long i = 0; i < m * m; i++)
            {
                long next = (prev + curr) % m;
                prev = curr;
                curr = next;
                if (prev == 0 && curr == 1)
                    return i + 1;
            }
            return m * m;
        }
    }
}
