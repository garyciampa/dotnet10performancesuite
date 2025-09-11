# Contributing to dotnet-10-performance-suite

Thanks for your interest in contributing — contributions are welcome.

How to contribute

1. Fork the repository and create a feature branch named using the pattern `feat/<short-description>` or `fix/<short-description>`.
2. Keep changes focused and small. Open separate PRs for independent changes.
3. Include tests where applicable and ensure the solution builds for the supported target frameworks:
   - `dotnet build -c Release -f net10.0`
   - `dotnet build -c Release -f net9.0`
4. Run unit tests (if added):
   - `dotnet test --configuration Release`
5. For performance-related changes: include BenchmarkDotNet results showing baseline and your changes. Use the built-in benchmarks in `src/PerfBenchmarks` and prefer running targeted benchmarks with `--filter`.

Code style and quality

- Format code with `dotnet format` before committing.
- Keep public APIs stable; document breaking changes in the PR description.
- Add XML doc comments for public APIs.

Submitting a pull request

- Rebase or merge the latest `main` (or target branch) before opening the PR.
- Provide a clear description and motivation for the change.
- For performance changes, include a short summary of benchmark results and the commands used to produce them.

Issue reporting

- If you find a bug, open an issue with a minimal reproduction, environment details (OS, .NET SDK version), and steps to reproduce.

Thank you for helping improve this project!