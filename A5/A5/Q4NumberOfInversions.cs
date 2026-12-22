using System;
using TestCommon;

namespace A5
{
    public class Q4NumberOfInversions : Processor
    {
        public Q4NumberOfInversions(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long[], long>)Solve);

        public virtual long Solve(long n, long[] a)
        {
            long[] arr = (long[])a.Clone();
            long[] temp = new long[arr.Length];
            return MergeSortCount(arr, temp, 0, arr.Length - 1);
        }

        private static long MergeSortCount(long[] arr, long[] temp, int left, int right)
        {
            if (left >= right) return 0;
            int mid = left + (right - left) / 2;
            long count = MergeSortCount(arr, temp, left, mid);
            count += MergeSortCount(arr, temp, mid + 1, right);
            count += MergeCount(arr, temp, left, mid, right);
            return count;
        }

        private static long MergeCount(long[] arr, long[] temp, int left, int mid, int right)
        {
            int i = left, j = mid + 1, k = left;
            long inversions = 0;
            while (i <= mid && j <= right)
            {
                if (arr[i] <= arr[j])
                {
                    temp[k++] = arr[i++];
                }
                else
                {
                    temp[k++] = arr[j++];
                    inversions += (mid - i + 1);
                }
            }
            while (i <= mid) temp[k++] = arr[i++];
            while (j <= right) temp[k++] = arr[j++];
            for (int idx = left; idx <= right; idx++)
                arr[idx] = temp[idx];
            return inversions;
        }
    }
}
