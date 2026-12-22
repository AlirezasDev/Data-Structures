using System;
using System.Collections.Generic;
using TestCommon;

namespace A7
{
    public class Q3MaximizingArithmeticExpression : Processor
    {
        public Q3MaximizingArithmeticExpression(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<string, long>)Solve);

        public long Solve(string expression)
        {
            var digits = new List<long>();
            var ops = new List<char>();
            for (int i = 0; i < expression.Length; i++)
            {
                if (i % 2 == 0) digits.Add(expression[i] - '0');
                else ops.Add(expression[i]);
            }

            int n = digits.Count;
            long[,] minVal = new long[n, n];
            long[,] maxVal = new long[n, n];
            for (int i = 0; i < n; i++)
            {
                minVal[i, i] = digits[i];
                maxVal[i, i] = digits[i];
            }

            for (int len = 1; len < n; len++)
            {
                for (int i = 0; i < n - len; i++)
                {
                    int j = i + len;
                    long lo = long.MaxValue;
                    long hi = long.MinValue;
                    for (int k = i; k < j; k++)
                    {
                        char op = ops[k];
                        long a = Eval(maxVal[i, k], maxVal[k + 1, j], op);
                        long b = Eval(maxVal[i, k], minVal[k + 1, j], op);
                        long c = Eval(minVal[i, k], maxVal[k + 1, j], op);
                        long d = Eval(minVal[i, k], minVal[k + 1, j], op);
                        lo = Math.Min(lo, Math.Min(Math.Min(a, b), Math.Min(c, d)));
                        hi = Math.Max(hi, Math.Max(Math.Max(a, b), Math.Max(c, d)));
                    }
                    minVal[i, j] = lo;
                    maxVal[i, j] = hi;
                }
            }
            return maxVal[0, n - 1];
        }

        private static long Eval(long a, long b, char op) => op switch
        {
            '+' => a + b,
            '-' => a - b,
            '*' => a * b,
            _ => throw new ArgumentException($"Unknown operator: {op}")
        };
    }
}
