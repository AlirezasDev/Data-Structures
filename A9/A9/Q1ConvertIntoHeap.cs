using System;
using System.Collections.Generic;
using TestCommon;

namespace A9
{
    public class Q1ConvertIntoHeap : Processor
    {
        public Q1ConvertIntoHeap(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long[], Tuple<long, long>[]>)Solve);

        public Tuple<long, long>[] Solve(long[] array)
        {
            long[] a = (long[])array.Clone();
            var swaps = new List<Tuple<long, long>>();
            int n = a.Length;
            for (int i = n / 2 - 1; i >= 0; i--)
            {
                SiftDown(a, n, i, swaps);
            }
            return swaps.ToArray();
        }

        private static void SiftDown(long[] a, int n, int i, List<Tuple<long, long>> swaps)
        {
            while (true)
            {
                int minIdx = i;
                int left = 2 * i + 1;
                int right = 2 * i + 2;
                if (left < n && a[left] < a[minIdx]) minIdx = left;
                if (right < n && a[right] < a[minIdx]) minIdx = right;
                if (minIdx == i) break;
                swaps.Add(Tuple.Create((long)i, (long)minIdx));
                (a[i], a[minIdx]) = (a[minIdx], a[i]);
                i = minIdx;
            }
        }
    }
}
