using System;
using System.Collections;

namespace A10
{
    public class Q4BloomFilter
    {
        private readonly BitArray Filter;
        private readonly Func<string, int>[] HashFunctions;

        public Q4BloomFilter(int filterSize, int hashFnCount)
        {
            Filter = new BitArray(filterSize);
            HashFunctions = new Func<string, int>[hashFnCount];

            ulong[] bases = { 31, 131, 257, 65599, 1313, 13131, 313, 5381 };
            ulong[] primes = { 1000000007, 1000000009, 1000000021, 1000000033, 1000000087, 1000000093, 1000000097, 1000000103 };

            for (int i = 0; i < hashFnCount; i++)
            {
                ulong x = bases[i % bases.Length] + (ulong)(i * 17);
                ulong p = primes[i % primes.Length];
                HashFunctions[i] = str =>
                {
                    ulong h = 0;
                    for (int k = 0; k < str.Length; k++)
                    {
                        h = (h * x + str[k]) % p;
                    }
                    return (int)(h % (ulong)filterSize);
                };
            }
        }

        public void Add(string str)
        {
            for (int i = 0; i < HashFunctions.Length; i++)
            {
                Filter[HashFunctions[i](str)] = true;
            }
        }

        public bool Test(string str)
        {
            for (int i = 0; i < HashFunctions.Length; i++)
            {
                if (!Filter[HashFunctions[i](str)])
                    return false;
            }
            return true;
        }
    }
}
