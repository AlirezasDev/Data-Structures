using System;
using System.Collections.Generic;
using TestCommon;

namespace A9
{
    public class Q3ParallelProcessing : Processor
    {
        public Q3ParallelProcessing(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long[], Tuple<long, long>[]>)Solve);

        public Tuple<long, long>[] Solve(long threadCount, long[] jobDuration)
        {
            var pq = new PriorityQueue<(long FreeTime, long ThreadId), (long FreeTime, long ThreadId)>(
                Comparer<(long FreeTime, long ThreadId)>.Create((a, b) =>
                {
                    int cmp = a.FreeTime.CompareTo(b.FreeTime);
                    return cmp != 0 ? cmp : a.ThreadId.CompareTo(b.ThreadId);
                }));

            for (long t = 0; t < threadCount; t++)
                pq.Enqueue((0, t), (0, t));

            var result = new Tuple<long, long>[jobDuration.Length];
            for (int i = 0; i < jobDuration.Length; i++)
            {
                var (freeTime, threadId) = pq.Dequeue();
                result[i] = Tuple.Create(threadId, freeTime);
                long nextFree = freeTime + jobDuration[i];
                pq.Enqueue((nextFree, threadId), (nextFree, threadId));
            }
            return result;
        }
    }
}
