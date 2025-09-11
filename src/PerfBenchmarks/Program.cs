using BenchmarkDotNet.Running;

// Use BenchmarkSwitcher so the user can filter benchmarks via command-line args.
BenchmarkSwitcher.FromAssembly(typeof(PerfBenchmarks.SumBenchmarks).Assembly).Run(args);
