using System;
using TestCommon;

namespace A3
{
    public class Q3FibonacciLastDigit : Processor
    {
        public Q3FibonacciLastDigit(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long>)Solve);

        public long Solve(long n)
        {
            if (n <= 1) return n;
            long prev = 0, curr = 1;
            long reduced = n % 60;
            if (reduced <= 1) return reduced;
            for (long i = 2; i <= reduced; i++)
            {
                long next = (prev + curr) % 10;
                prev = curr;
                curr = next;
            }
            return curr;
        }
    }
}
