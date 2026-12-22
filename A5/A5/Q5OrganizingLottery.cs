using System;
using TestCommon;

namespace A5
{
    public class Q5OrganizingLottery : Processor
    {
        public Q5OrganizingLottery(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long[], long[], long[], long[]>)Solve);

        public virtual long[] Solve(long[] points, long[] startSegments, long[] endSegment)
        {
            int s = startSegments.Length;
            int p = points.Length;
            var events = new (long Coord, int Type, int Index)[2 * s + p];
            int idx = 0;
            for (int i = 0; i < s; i++)
            {
                events[idx++] = (startSegments[i], 0, -1);
                events[idx++] = (endSegment[i], 2, -1);
            }
            for (int i = 0; i < p; i++)
            {
                events[idx++] = (points[i], 1, i);
            }

            Array.Sort(events, (a, b) =>
            {
                int cmp = a.Coord.CompareTo(b.Coord);
                return cmp != 0 ? cmp : a.Type.CompareTo(b.Type);
            });

            long[] counts = new long[p];
            long active = 0;
            foreach (var ev in events)
            {
                if (ev.Type == 0) active++;
                else if (ev.Type == 2) active--;
                else counts[ev.Index] = active;
            }
            return counts;
        }
    }
}
