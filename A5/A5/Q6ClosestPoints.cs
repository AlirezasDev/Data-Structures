using System;
using System.Collections.Generic;
using TestCommon;

namespace A5
{
    public class Q6ClosestPoints : Processor
    {
        public Q6ClosestPoints(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long[], long[], double>)Solve);

        public virtual double Solve(long n, long[] xPoints, long[] yPoints)
        {
            var pts = new (long X, long Y)[n];
            for (int i = 0; i < n; i++)
                pts[i] = (xPoints[i], yPoints[i]);

            Array.Sort(pts, (a, b) => a.X != b.X ? a.X.CompareTo(b.X) : a.Y.CompareTo(b.Y));
            double d = ClosestRec(pts, 0, (int)n - 1);
            return Math.Round(d, 4);
        }

        private static double Dist((long X, long Y) a, (long X, long Y) b)
        {
            double dx = a.X - b.X;
            double dy = a.Y - b.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        private static double ClosestRec((long X, long Y)[] pts, int left, int right)
        {
            if (right - left <= 3)
            {
                double minD = double.PositiveInfinity;
                for (int i = left; i <= right; i++)
                    for (int j = i + 1; j <= right; j++)
                        minD = Math.Min(minD, Dist(pts[i], pts[j]));
                return minD;
            }

            int mid = left + (right - left) / 2;
            long midX = pts[mid].X;
            double d = Math.Min(ClosestRec(pts, left, mid), ClosestRec(pts, mid + 1, right));

            var strip = new List<(long X, long Y)>();
            for (int i = left; i <= right; i++)
            {
                if (Math.Abs(pts[i].X - midX) < d)
                    strip.Add(pts[i]);
            }
            strip.Sort((a, b) => a.Y.CompareTo(b.Y));

            for (int i = 0; i < strip.Count; i++)
            {
                for (int j = i + 1; j < strip.Count && (strip[j].Y - strip[i].Y) < d; j++)
                {
                    d = Math.Min(d, Dist(strip[i], strip[j]));
                }
            }
            return d;
        }
    }
}
