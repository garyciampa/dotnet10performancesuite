using System;
using BenchmarkDotNet.Attributes;
using PerfSamples;

namespace PerfBenchmarks
{
    [MemoryDiagnoser]
    public class SumBenchmarks
    {
        private int[] values = null!;

        [Params(1000, 100_000)]
        public int N;

        [GlobalSetup]
        public void Setup()
        {
            var rnd = new Random(42);
            values = new int[N];
            for (int i = 0; i < N; i++) values[i] = rnd.Next(0, 100);
        }

        [Benchmark]
        public long LoopSum() => SampleAlgorithms.LoopSum(values);

        [Benchmark]
        public long LinqSum() => SampleAlgorithms.LinqSum(values);
    }

    [MemoryDiagnoser]
    public class StringConcatBenchmarks
    {
        private string a = "Hello ";
        private string b = "from ";
        private string c = "dotnet10";

        [Benchmark]
        public string Plus() => StringSamples.ConcatUsingPlus(a, b, c);

        [Benchmark]
        public string StringBuilder() => StringSamples.ConcatUsingStringBuilder(a, b, c);

        [Benchmark]
        public string StringCreate() => StringSamples.ConcatUsingStringCreate(a, b, c);
    }

    [MemoryDiagnoser]
    public class JsonBenchmarks
    {
        private object obj = null!;

        [GlobalSetup]
        public void Setup() => obj = new { Id = 123, Name = "Test", Timestamp = DateTime.UtcNow };

        [Benchmark]
        public string Default() => JsonSamples.SerializeDefault(obj);

        [Benchmark]
        public string Optimized() => JsonSamples.SerializeOptimized(obj);
    }

    [MemoryDiagnoser]
    public class PoolBenchmarks
    {
        [Params(1024, 1024 * 1024)]
        public int Size;

        [Benchmark]
        public void RentAndReturn()
        {
            PoolSamples.ProcessWithArrayPool(Size, buffer => { buffer[0] = 1; });
        }
    }
}
