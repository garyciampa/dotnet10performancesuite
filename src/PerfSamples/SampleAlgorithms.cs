using System;
using System.Linq;

namespace PerfSamples
{
    /// <summary>
    /// Simple numeric aggregation samples.
    /// </summary>
    public static class SampleAlgorithms
    {
        /// <summary>
        /// Sum integers using a for loop.
        /// </summary>
        public static long LoopSum(int[] values)
        {
            long s = 0;
            for (int i = 0; i < values.Length; i++)
                s += values[i];
            return s;
        }

        /// <summary>
        /// Sum integers using LINQ.
        /// </summary>
        public static long LinqSum(int[] values)
        {
            return values.LongSum();
        }

        // Provide an extension to avoid depending on System.Linq query overhead when not needed
        private static long LongSum(this int[] values)
        {
            long s = 0;
            foreach (var v in values) s += v;
            return s;
        }
    }
}
