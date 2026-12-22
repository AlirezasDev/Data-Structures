using System;
using TestCommon;

namespace A3
{
    public class Q5LCM : Processor
    {
        public Q5LCM(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long, long>)Solve);

        public long Solve(long a, long b)
        {
            if (a == 0 || b == 0) return 0;
            long x = a, y = b;
            while (y != 0)
            {
                long tmp = x % y;
                x = y;
                y = tmp;
            }
            return (a / x) * b;
        }
    }
}
