# dotnet-10-performance-suite

[![Contribute](https://img.shields.io/badge/CONTRIBUTING-md-blue.svg)](CONTRIBUTING.md) [![Code of Conduct](https://img.shields.io/badge/CODE_OF_CONDUCT-yes-brightgreen.svg)](CODE_OF_CONDUCT.md)

This repository contains small samples and benchmarks demonstrating performance improvements and modern patterns in .NET 10. The code is inspired by the Microsoft blog post: https://devblogs.microsoft.com/dotnet/performance-improvements-in-net-10/

![StringConcat comparison](results/stringconcat-comparison.svg)

## Structure

- `src/PerfSamples`: class library with small sample implementations (loop vs LINQ, string concat idioms, JSON serialization examples, ArrayPool usage).
- `src/PerfDemo`: console app that runs short demos and prints timings for quick validation.
- `src/PerfBenchmarks`: BenchmarkDotNet project with microbenchmarks to measure differences. Benchmark results are written to `src/PerfBenchmarks/BenchmarkDotNet.Artifacts/results/`.

## Prerequisites

- .NET 10 SDK installed (preview/RC when applicable). Verify with `dotnet --version`.
- For consistent benchmark results, run on a machine with minimal background activity and with power plan set to "High performance" (BenchmarkDotNet may adjust this automatically).

## How to build and run

1. Restore and build (Release recommended for benchmarks):
   ```powershell
   dotnet restore
   dotnet build -c Release
   ```

2. Run the demo (quick validation):
   ```powershell
   dotnet run --project src/PerfDemo/PerfDemo.csproj -c Release
   ```

3. Run all benchmarks (this will take several minutes):
   ```powershell
   dotnet run -c Release --project src/PerfBenchmarks/PerfBenchmarks.csproj
   ```

4. Run a single benchmark (use `--filter` with a wildcard):
   ```powershell
   dotnet run -c Release --project src/PerfBenchmarks/PerfBenchmarks.csproj -- --filter "*PoolBenchmarks*"
   ```

### Building for a specific framework

The projects in this repository now multi-target `net9.0` and `net10.0`. To build or run for a specific framework, pass the `-f` / `--framework` option to the CLI or use the `-p:TargetFramework` MSBuild property. Examples:

```powershell
# Build for .NET 9
dotnet build -c Release -f net9.0

# Run the demo for .NET 9
dotnet run -c Release -f net9.0 --project src/PerfDemo/PerfDemo.csproj

# Run benchmarks for .NET 9
dotnet run -c Release -f net9.0 --project src/PerfBenchmarks/PerfBenchmarks.csproj -- --filter "*PoolBenchmarks*"

# Build for .NET 10
dotnet build -c Release -f net10.0
```

Notes:
- If you omit `-f`, the SDK will build all target frameworks by default (multi-targeting); that may increase build time.
- Use framework-specific runs when comparing results across different runtimes or SDKs.

## Benchmark best practices (annotations)

- Always run benchmarks in `Release` mode with no debugger attached.
- Isolate the machine as much as possible: close unneeded apps and network-heavy services.
- Prefer running benchmarks multiple times at different times of day and average results.
- Keep `BenchmarkDotNet.Artifacts/` in `.gitignore` (this repo already ignores them). If you want to store a reproducible snapshot, export the generated HTML/CSV files to a separate `results/` directory and commit only those files (or attach them to a release), not the entire `BenchmarkDotNet.Artifacts/` folder.
- Use `--filter` to target specific benchmarks when iterating on a change.
- When comparing across runtimes or SDKs, pin the exact SDK version used and record it in the results (BenchmarkDotNet includes runtime and SDK information in the reports).

## Interpreting results

- BenchmarkDotNet exports detailed reports in HTML and CSV under `src/PerfBenchmarks/BenchmarkDotNet.Artifacts/results/`.
- Use the generated HTML for human-readable reports and CSV for automated processing or graphs.
- Memory diagnostics are included when `[MemoryDiagnoser]` is used on benchmark classes; check the `Allocated` column for per-op allocations.

**Single-benchmark summary**: a concise HTML summary for the StringConcat benchmark run on .NET 10 has been generated at `results/stringconcat-net10-summary.html`. Use this file for a quick human-readable snapshot of the mean per-op times and allocations for `ConcatUsingPlus`, `ConcatUsingStringBuilder`, and `ConcatUsingStringCreate`.

## CI guidance

- In CI, avoid running full BenchmarkDotNet reports on every push — prefer running them on scheduled runs or when preparing a release; they are time-consuming and environment-sensitive.
- Use CI to build and run unit tests; if you need to run benchmarks in CI, run a smaller subset and publish the resulting HTML/CSV to build artifacts.

## CI notes:

- The GitHub Actions workflow (`.github/workflows/ci.yml`) now builds both `net9.0` and `net10.0` by default (matrix). That means pushes and PRs will run builds for both targets.
- You can manually trigger the workflow from the Actions tab and select the `framework` input (`all`, `net9.0`, or `net10.0`) to run only one target.
- The workflow includes an optional `benchmarks` job that is only enabled for manual dispatch (and only for `net10.0` by default); this prevents slow benchmark runs from running on every push.

## Contribution & license

Contributions welcome. Open issues or PRs for new samples or benchmark scenarios.

License: MIT — see `LICENSE` file.