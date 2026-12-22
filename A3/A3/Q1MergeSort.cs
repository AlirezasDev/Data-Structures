using System;
using TestCommon;

namespace A3
{
    public class Q1MergeSort : Processor
    {
        public Q1MergeSort(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long[], long[]>)Solve);

        public long[] Solve(long n, long[] a)
        {
            long[] arr = (long[])a.Clone();
            long[] temp = new long[arr.Length];
            MergeSort(arr, temp, 0, arr.Length - 1);
            return arr;
        }

        private static void MergeSort(long[] arr, long[] temp, int left, int right)
        {
            if (left >= right) return;
            int mid = left + (right - left) / 2;
            MergeSort(arr, temp, left, mid);
            MergeSort(arr, temp, mid + 1, right);
            Merge(arr, temp, left, mid, right);
        }

        private static void Merge(long[] arr, long[] temp, int left, int mid, int right)
        {
            int i = left, j = mid + 1, k = left;
            while (i <= mid && j <= right)
            {
                if (arr[i] <= arr[j]) temp[k++] = arr[i++];
                else temp[k++] = arr[j++];
            }
            while (i <= mid) temp[k++] = arr[i++];
            while (j <= right) temp[k++] = arr[j++];
            for (int idx = left; idx <= right; idx++)
                arr[idx] = temp[idx];
        }
    }
}
