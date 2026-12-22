using System;
using System.Collections.Generic;
using TestCommon;

namespace A10
{
    public class Q2HashingWithChain : Processor
    {
        public const long BigPrimeNumber = 1000000007;
        public const long ChosenX = 263;

        public Q2HashingWithChain(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, string[], string[]>)Solve);

        public static long PolyHash(string str, int start, int count, long p = BigPrimeNumber, long x = ChosenX)
        {
            long hash = 0;
            for (int i = start + count - 1; i >= start; i--)
            {
                hash = (hash * x + str[i]) % p;
            }
            return hash;
        }

        public string[] Solve(long bucketCount, string[] commands)
        {
            var buckets = new LinkedList<string>[bucketCount];
            for (int i = 0; i < bucketCount; i++)
                buckets[i] = new LinkedList<string>();

            var output = new List<string>();
            foreach (string cmd in commands)
            {
                var parts = cmd.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 2) continue;
                string op = parts[0];
                string arg = parts[1];

                if (op == "check")
                {
                    int idx = int.Parse(arg);
                    output.Add(buckets[idx].Count == 0 ? "-" : string.Join(" ", buckets[idx]));
                }
                else
                {
                    int idx = (int)(PolyHash(arg, 0, arg.Length) % bucketCount);
                    var chain = buckets[idx];
                    if (op == "add")
                    {
                        if (!chain.Contains(arg))
                            chain.AddFirst(arg);
                    }
                    else if (op == "del")
                    {
                        chain.Remove(arg);
                    }
                    else if (op == "find")
                    {
                        output.Add(chain.Contains(arg) ? "yes" : "no");
                    }
                }
            }
            return output.ToArray();
        }
    }
}
