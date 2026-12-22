using System;
using System.Collections.Generic;
using TestCommon;

namespace A4
{
    public class Q5MaximizeNumberOfPrizePlaces : Processor
    {
        public Q5MaximizeNumberOfPrizePlaces(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long[]>)Solve);

        public virtual long[] Solve(long n)
        {
            var prizes = new List<long>();
            long remaining = n;
            long k = 1;
            while (remaining > 2 * k)
            {
                prizes.Add(k);
                remaining -= k;
                k++;
            }
            prizes.Add(remaining);
            return prizes.ToArray();
        }
    }
}
