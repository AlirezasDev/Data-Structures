using System;
using TestCommon;

namespace A5
{
    public class Q2MajorityElement : Processor
    {
        public Q2MajorityElement(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long[], long>)Solve);

        public virtual long Solve(long n, long[] a)
        {
            long candidate = 0;
            int count = 0;
            for (int i = 0; i < a.Length; i++)
            {
                if (count == 0)
                {
                    candidate = a[i];
                    count = 1;
                }
                else if (a[i] == candidate)
                {
                    count++;
                }
                else
                {
                    count--;
                }
            }

            long freq = 0;
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] == candidate) freq++;
            }
            return freq > n / 2 ? 1 : 0;
        }
    }
}
