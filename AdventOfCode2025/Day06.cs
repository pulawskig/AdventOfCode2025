using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode2025;

public sealed partial class Day06 : BaseDay
{
    public enum Operation
    {
        Add,
        Multiply,
    }

    private (Operation Operation, long[] Values)[] _input1;
    private (Operation Operation, long[] Values)[] _input2;
    
    [GeneratedRegex(@"(\*|\+)(\s+)")]
    private partial Regex _operationRegex();

    public Day06()
    {
        _input1 = ParseInput_Part1(File.ReadAllLines(InputFilePath));
        _input2 = ParseInput_Part2(File.ReadAllLines(InputFilePath));
    }

    public (Operation Operation, long[] Values)[] ParseInput_Part1(string[] inputLines)
    {
        var allLines = inputLines
            .Select(line => line.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .ToArray();
        
        var operations = allLines
            .Last()
            .Select(c => c switch
            {
                "*" => Operation.Multiply,
                _ => Operation.Add,
            })
            .ToArray();

        var result = new (Operation operation, long[] Values)[operations.Length];
        
        for (var j = 0; j < allLines[0].Length; j++)
        {
            var values = new long[allLines.Length - 1];
            for (var i = 0; i < allLines.Length - 1; i++)
            {
                values[i] = long.Parse(allLines[i][j]);
            }

            result[j] = (operations[j], values);
        }

        return result;
    }

    public (Operation Operation, long[] Values)[] ParseInput_Part2(string[] inputLines)
    {
        (Operation Operation, int Size)[] operations = (inputLines.Last() + " ")
            .WrapInEnumerable()
            .SelectMany(s => _operationRegex().Matches(s))
            .Select(m => (m.Groups[1].Value == "*" ? Operation.Multiply : Operation.Add, m.Groups[2].Length))
            .ToArray();

        var allLengths = operations.Select(o => o.Size).ToArray();

        var allValues = inputLines
            .SkipLast(1)
            .Select(line => SplitLine(line, allLengths).ToArray())
            .ToArray();

        var result = new (Operation operation, long[] Values)[operations.Length];

        var preparedValues = operations
            .Index()
            .Select(op => (op.Index, op.Item.Operation, op.Item.Size, Values: allValues.Select(line => line[op.Index]).ToArray()));

        foreach (var preparedValue in preparedValues)
        {
            var values = new long[preparedValue.Size];
            StringBuilder builder = new();
            for (var i = 0; i < preparedValue.Size; i++)
            {
                builder.Clear();
                foreach (var value in preparedValue.Values)
                {
                    builder.Append(value[i]);
                }
                values[i] = long.Parse(builder.ToString());
            }

            result[preparedValue.Index] = (preparedValue.Operation, values);
        }

        return result;
    }

    public override async ValueTask<string> Solve_1()
    {
        return Solve(_input1);
    }

    public override async ValueTask<string> Solve_2()
    {
        return Solve(_input2);
    }

    public string Solve((Operation Operation, long[] Values)[] input)
    {
        return input
            .Select(op => op.Operation switch
            {
                Operation.Multiply => op.Values.Aggregate((a, b) => a * b),
                _ => op.Values.Sum(),
            })
            .Sum()
            .ToString();
    }

    private static IEnumerable<string> SplitLine(string line, IEnumerable<int> lengths)
    {
        var currentIndex = 0;
        foreach (var length in lengths)
        {
            yield return line.Substring(currentIndex, length);
            currentIndex += length + 1;
        }
    }
}