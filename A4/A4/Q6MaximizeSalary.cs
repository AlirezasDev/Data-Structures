using System;
using System.Linq;
using TestCommon;

namespace A4
{
    public class Q6MaximizeSalary : Processor
    {
        public Q6MaximizeSalary(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long[], string>)Solve);

        public virtual string Solve(long n, long[] numbers)
        {
            var strs = numbers.Select(x => x.ToString()).ToArray();
            Array.Sort(strs, (a, b) => string.CompareOrdinal(b + a, a + b));
            return string.Concat(strs);
        }
    }
}
