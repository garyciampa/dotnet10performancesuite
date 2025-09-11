# Release notes — v0.1.0

## StringConcat benchmarks — .NET 9 vs .NET 10 (summary)

Environment
- Host: Windows 11, Intel Core i7-11370H 3.30GHz
- Benchmark framework: BenchmarkDotNet v0.15.2
- Runtimes:
  - .NET 9 runtime: 9.0.9
  - .NET 10 runtime: 10.0.0 (10.0.25.45207)

Summary table (mean per-op time)

| Method | .NET 9 (mean) | .NET 10 (mean) | Change | % faster (.NET 10 vs .NET 9) |
|---|---:|---:|---:|---:|
| ConcatUsingPlus | 13.856 ns | 12.177 ns | -1.679 ns | 12.1% |
| ConcatUsingStringBuilder | 60.188 ns | 45.392 ns | -14.796 ns | 24.6% |
| ConcatUsingStringCreate | 15.216 ns | 13.138 ns | -2.078 ns | 13.7% |

Allocations per operation (managed)
- ConcatUsingPlus: 64 B (both runtimes)
- ConcatUsingStringBuilder: 272 B (both runtimes)
- ConcatUsingStringCreate: 64 B (both runtimes)

Notes
- The .NET 10 runtime shows consistent improvements across the string-concatenation idioms measured here. The largest improvement is observed for the `StringBuilder` approach (~24.6% mean time reduction).
- These results are a single snapshot for the host and SDK versions listed above. For rigorous conclusions, repeat runs on multiple machines and aggregate results.

Reproducibility
- Full, detailed BenchmarkDotNet reports (CSV/HTML) are available in the repository under `src/PerfBenchmarks/BenchmarkDotNet.Artifacts/results/` and the release assets.
- To reproduce locally:
  - Build: `dotnet build -c Release -f net10.0` and/or `-f net9.0`
  - Run the string-concat benchmarks: `dotnet run -c Release --project src/PerfBenchmarks/PerfBenchmarks.csproj -- --filter "*StringConcatBenchmarks*"`

