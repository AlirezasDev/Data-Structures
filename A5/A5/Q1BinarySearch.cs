using System;
using TestCommon;

namespace A5
{
    public class Q1BinarySearch : Processor
    {
        public Q1BinarySearch(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long[], long[], long[]>)Solve);

        public virtual long[] Solve(long[] a, long[] b)
        {
            long[] result = new long[b.Length];
            for (int i = 0; i < b.Length; i++)
            {
                result[i] = BinarySearch(a, b[i]);
            }
            return result;
        }

        private static long BinarySearch(long[] arr, long key)
        {
            int lo = 0, hi = arr.Length - 1;
            while (lo <= hi)
            {
                int mid = lo + (hi - lo) / 2;
                if (arr[mid] == key) return mid;
                if (arr[mid] < key) lo = mid + 1;
                else hi = mid - 1;
            }
            return -1;
        }
    }
}
