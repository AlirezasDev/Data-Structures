using System;
using System.Linq;
using TestCommon;

namespace A2
{
    public class Q2FastMaxPairWise : Processor
    {
        public Q2FastMaxPairWise(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            Solve(inStr.Split(new char[] { '\n', '\r', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => long.Parse(s))
                .ToArray()).ToString();

        public virtual long Solve(long[] numbers)
        {
            int maxIdx1 = -1;
            for (int i = 0; i < numbers.Length; i++)
            {
                if (maxIdx1 == -1 || numbers[i] > numbers[maxIdx1])
                    maxIdx1 = i;
            }
            int maxIdx2 = -1;
            for (int i = 0; i < numbers.Length; i++)
            {
                if (i != maxIdx1 && (maxIdx2 == -1 || numbers[i] > numbers[maxIdx2]))
                    maxIdx2 = i;
            }
            return numbers[maxIdx1] * numbers[maxIdx2];
        }
    }
}
