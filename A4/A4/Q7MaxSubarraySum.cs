using System;
using TestCommon;

namespace A4
{
    public class Q7MaxSubarraySum : Processor
    {
        public Q7MaxSubarraySum(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long[], long>)Solve);

        public virtual long Solve(long n, long[] numbers)
        {
            long best = numbers[0];
            long current = numbers[0];
            for (int i = 1; i < numbers.Length; i++)
            {
                current = Math.Max(numbers[i], current + numbers[i]);
                if (current > best) best = current;
            }
            return best;
        }
    }
}
