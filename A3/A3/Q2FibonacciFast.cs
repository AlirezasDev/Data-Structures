using System;
using TestCommon;

namespace A3
{
    public class Q2FibonacciFast : Processor
    {
        public Q2FibonacciFast(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long>)Solve);

        public long Solve(long n)
        {
            if (n <= 1) return n;
            long prev = 0, curr = 1;
            for (long i = 2; i <= n; i++)
            {
                long next = prev + curr;
                prev = curr;
                curr = next;
            }
            return curr;
        }
    }
}
