using System;
using TestCommon;

namespace A4
{
    public class Q1ChangingMoney : Processor
    {
        public Q1ChangingMoney(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long>)Solve);

        public virtual long Solve(long money)
        {
            long count = money / 10;
            money %= 10;
            count += money / 5;
            money %= 5;
            count += money;
            return count;
        }
    }
}
