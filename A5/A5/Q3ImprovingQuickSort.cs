using System;
using TestCommon;

namespace A5
{
    public class Q3ImprovingQuickSort : Processor
    {
        private static readonly Random Rng = new Random(42);

        public Q3ImprovingQuickSort(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long[], long[]>)Solve);

        public virtual long[] Solve(long n, long[] a)
        {
            long[] arr = (long[])a.Clone();
            QuickSort3(arr, 0, arr.Length - 1);
            return arr;
        }

        private static void QuickSort3(long[] arr, int left, int right)
        {
            while (left < right)
            {
                int pivotIdx = Rng.Next(left, right + 1);
                (arr[left], arr[pivotIdx]) = (arr[pivotIdx], arr[left]);
                long pivot = arr[left];

                int lt = left, i = left + 1, gt = right;
                while (i <= gt)
                {
                    if (arr[i] < pivot)
                    {
                        (arr[lt], arr[i]) = (arr[i], arr[lt]);
                        lt++;
                        i++;
                    }
                    else if (arr[i] > pivot)
                    {
                        (arr[i], arr[gt]) = (arr[gt], arr[i]);
                        gt--;
                    }
                    else
                    {
                        i++;
                    }
                }

                if (lt - left < right - gt)
                {
                    QuickSort3(arr, left, lt - 1);
                    left = gt + 1;
                }
                else
                {
                    QuickSort3(arr, gt + 1, right);
                    right = lt - 1;
                }
            }
        }
    }
}
