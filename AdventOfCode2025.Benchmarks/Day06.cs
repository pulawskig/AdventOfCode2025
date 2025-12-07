using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace AdventOfCode2025.Benchmarks;

[SimpleJob(RuntimeMoniker.Net10_0)]
[MemoryDiagnoser(false)]
public class Day06
{
    private AdventOfCode2025.Day06 _day;
    private string[] _lines;
    
    [GlobalSetup]
    public void Setup()
    {
        _day = new();
        _lines = File.ReadAllLines(_day.InputFilePath);
    }
    
    [Benchmark]
    public (AdventOfCode2025.Day06.Operation Operation, long[] Values)[] ParsePart1() => _day.ParseInput_Part1(_lines);
    
    [Benchmark]
    public (AdventOfCode2025.Day06.Operation Operation, long[] Values)[] ParsePart2() => _day.ParseInput_Part2(_lines);

    [Benchmark]
    public async ValueTask<string> Solve() => await _day.Solve_1();
}