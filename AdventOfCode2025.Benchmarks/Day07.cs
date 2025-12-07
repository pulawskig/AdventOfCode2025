using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace AdventOfCode2025.Benchmarks;

[SimpleJob(RuntimeMoniker.Net10_0)]
[MemoryDiagnoser(false)]
public class Day07
{
    private AdventOfCode2025.Day07 _day;
    private string[] _lines;
    
    [GlobalSetup]
    public void Setup()
    {
        _day = new();
        _lines = File.ReadAllLines(_day.InputFilePath);
    }
    
    [Benchmark]
    public (char Character, long Beams)[][] Parse() => _day.ParseInput(_lines);

    [Benchmark]
    public async ValueTask<string> Part1() => await _day.Solve_1();

    [Benchmark]
    public async ValueTask<string> Part2() => await _day.Solve_2();
}