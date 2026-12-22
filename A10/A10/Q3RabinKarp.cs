using System;
using System.Collections.Generic;
using TestCommon;

namespace A10
{
    public class Q3RabinKarp : Processor
    {
        private const long Prime = 1000000007;
        private const long Multiplier = 263;

        public Q3RabinKarp(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<string, string, long[]>)Solve);

        public long[] Solve(string pattern, string text)
        {
            int pLen = pattern.Length;
            int tLen = text.Length;
            if (pLen > tLen) return Array.Empty<long>();

            long pHash = Q2HashingWithChain.PolyHash(pattern, 0, pLen, Prime, Multiplier);
            long[] hashes = PreComputeHashes(text, pLen, Prime, Multiplier);
            var occurrences = new List<long>();

            for (int i = 0; i <= tLen - pLen; i++)
            {
                if (hashes[i] != pHash) continue;
                if (string.CompareOrdinal(text, i, pattern, 0, pLen) == 0)
                    occurrences.Add(i);
            }
            return occurrences.ToArray();
        }

        public static long[] PreComputeHashes(string T, int P, long p, long x)
        {
            int tLen = T.Length;
            long[] h = new long[tLen - P + 1];
            h[tLen - P] = Q2HashingWithChain.PolyHash(T, tLen - P, P, p, x);

            long y = 1;
            for (int i = 0; i < P; i++)
                y = (y * x) % p;

            for (int i = tLen - P - 1; i >= 0; i--)
            {
                long val = (x * h[i + 1] + T[i] - y * T[i + P]) % p;
                if (val < 0) val += p;
                h[i] = val;
            }
            return h;
        }
    }
}
