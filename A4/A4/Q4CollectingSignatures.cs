using System;
using System.Linq;
using TestCommon;

namespace A4
{
    public class Q4CollectingSignatures : Processor
    {
        public Q4CollectingSignatures(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long[], long[], long>)Solve);

        public virtual long Solve(long tenantCount, long[] startTimes, long[] endTimes)
        {
            var segments = Enumerable.Range(0, (int)tenantCount)
                .Select(i => (Start: startTimes[i], End: endTimes[i]))
                .OrderBy(s => s.End)
                .ToArray();

            long points = 0;
            long currentPoint = long.MinValue;
            foreach (var seg in segments)
            {
                if (currentPoint < seg.Start)
                {
                    currentPoint = seg.End;
                    points++;
                }
            }
            return points;
        }
    }
}
