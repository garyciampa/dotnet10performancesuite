using System;
using System.Diagnostics;
using PerfSamples;

Console.WriteLine("dotnet-10-performance-suite - PerfDemo\n");

// Prepare sample data
var rnd = new Random(42);
const int N = 1_000_000;
int[] values = new int[N];
for (int i = 0; i < N; i++) values[i] = rnd.Next(0, 100);

static void TimeAction(string name, Action action)
{
    var sw = Stopwatch.StartNew();
    action();
    sw.Stop();
    Console.WriteLine($"{name}: {sw.ElapsedMilliseconds} ms");
}

TimeAction("LoopSum", () => Console.WriteLine(SampleAlgorithms.LoopSum(values)));
TimeAction("LinqSum", () => Console.WriteLine(SampleAlgorithms.LinqSum(values)));

string a = "Hello ", b = "from ", c = "dotnet10";
TimeAction("ConcatPlus", () => Console.WriteLine(StringSamples.ConcatUsingPlus(a,b,c)));
TimeAction("ConcatStringBuilder", () => Console.WriteLine(StringSamples.ConcatUsingStringBuilder(a,b,c)));
TimeAction("ConcatStringCreate", () => Console.WriteLine(StringSamples.ConcatUsingStringCreate(a,b,c)));

var obj = new { Id = 123, Name = "Test", Timestamp = DateTime.UtcNow };
TimeAction("JsonDefault", () => Console.WriteLine(JsonSamples.SerializeDefault(obj)));
TimeAction("JsonOptimized", () => Console.WriteLine(JsonSamples.SerializeOptimized(obj)));

Console.WriteLine("\nPool sample: renting a 1MB buffer and writing a byte.");
PoolSamples.ProcessWithArrayPool(1_024 * 1_024, buffer => { buffer[0] = 0x42; Console.WriteLine("Wrote to rented buffer[0]"); });

Console.WriteLine("\nDemo complete.");
