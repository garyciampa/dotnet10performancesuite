using System;
using System.Buffers;

namespace PerfSamples
{
    /// <summary>
    /// Examples using ArrayPool to reduce allocations.
    /// </summary>
    public static class PoolSamples
    {
        public static void ProcessWithArrayPool(int size, Action<byte[]> action)
        {
            var pool = ArrayPool<byte>.Shared;
            var buffer = pool.Rent(size);
            try
            {
                action(buffer);
            }
            finally
            {
                pool.Return(buffer);
            }
        }
    }
}
