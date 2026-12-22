using System;
using System.Collections.Generic;
using TestCommon;

namespace A8
{
    public class Q3PacketProcessing : Processor
    {
        public Q3PacketProcessing(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long[], long[], long[]>)Solve);

        public long[] Solve(long bufferSize, long[] arrivalTimes, long[] processingTimes)
        {
            int n = arrivalTimes.Length;
            long[] result = new long[n];
            var finishTimes = new Queue<long>();
            long lastFinish = 0;

            for (int i = 0; i < n; i++)
            {
                long arrival = arrivalTimes[i];
                long duration = processingTimes[i];

                while (finishTimes.Count > 0 && finishTimes.Peek() <= arrival)
                    finishTimes.Dequeue();

                if (finishTimes.Count >= bufferSize)
                {
                    result[i] = -1;
                }
                else
                {
                    long start = finishTimes.Count == 0 ? arrival : Math.Max(arrival, lastFinish);
                    lastFinish = start + duration;
                    finishTimes.Enqueue(lastFinish);
                    result[i] = start;
                }
            }
            return result;
        }
    }
}
