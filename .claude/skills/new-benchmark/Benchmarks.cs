using BenchmarkDotNet.Attributes;

// Needed for TieringConfig below:
// using BenchmarkDotNet.Configs;
// using BenchmarkDotNet.Jobs;

namespace __PROJECT__
{
    // Run from the project folder with:  dotnet run -c Release
    // The results are written to BenchmarkDotNet.Artifacts in that folder.
    //
    // Optional, uncomment what is needed.
    //
    // Show the generated assembly of each benchmark, 3 calls deep:
    // [DisassemblyDiagnoser(3, printSource: true, exportHtml: true)]
    //
    // Run every benchmark once with tiered compilation and once without:
    // [Config(typeof(TieringConfig))]
    [MemoryDiagnoser]
    public class Benchmarks
    {
        // Run every benchmark once per value:
        // [Params(1_000, 10_000, 100_000)]
        // public int Iterations { get; set; }

        // Runs once before the benchmarks, to prepare data:
        // [GlobalSetup]
        // public void Setup()
        // {
        // }

        // Mark one benchmark with [Benchmark(Baseline = true)] to get a Ratio column.
        [Benchmark]
        public int Example()
        {
            return 0;
        }
    }

    // public class TieringConfig : ManualConfig
    // {
    //     public TieringConfig()
    //     {
    //         AddJob(Job.Default.WithId("Tiered"));
    //         AddJob(Job.Default.WithEnvironmentVariable("DOTNET_TieredCompilation", "0").WithId("TC=0"));
    //     }
    // }
}