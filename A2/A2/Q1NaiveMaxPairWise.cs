using System;
using System.Linq;
using TestCommon;

namespace A2
{
    public class Q1NaiveMaxPairWise : Processor
    {
        public Q1NaiveMaxPairWise(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            Solve(inStr.Split(new char[] { '\n', '\r', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => long.Parse(s))
                .ToArray()).ToString();

        public virtual long Solve(long[] numbers)
        {
            long maxProduct = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                for (int j = i + 1; j < numbers.Length; j++)
                {
                    long product = numbers[i] * numbers[j];
                    if (product > maxProduct)
                        maxProduct = product;
                }
            }
            return maxProduct;
        }
    }
}
