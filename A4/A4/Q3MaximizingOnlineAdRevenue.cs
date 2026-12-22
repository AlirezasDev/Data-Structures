using System;
using TestCommon;

namespace A4
{
    public class Q3MaximizingOnlineAdRevenue : Processor
    {
        public Q3MaximizingOnlineAdRevenue(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long[], long[], long>)Solve);

        public virtual long Solve(long slotCount, long[] adRevenue, long[] averageDailyClick)
        {
            long[] a = (long[])adRevenue.Clone();
            long[] b = (long[])averageDailyClick.Clone();
            Array.Sort(a);
            Array.Sort(b);
            long total = 0;
            for (int i = 0; i < slotCount; i++)
            {
                total += a[i] * b[i];
            }
            return total;
        }
    }
}
