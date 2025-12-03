namespace AdventOfCode2025;

public class Day01 : BaseDay
{
    private readonly string[] _input;

    public Day01()
    {
        _input = File.ReadAllLines(InputFilePath);
    }

    public override async ValueTask<string> Solve_1()
    {
        var zeroes = 0;

        var xxx = _input
            .Select(line => int.Parse(line[1..]) * line[0] switch
            {
                'L' => -1,
                _ => 1
            })
            .Prepend(50)
            .Aggregate((a, b) =>
            {
                var sum = a + b;
                if (sum < 0) sum += 100;
                sum %= 100;
                
                if (sum == 0) zeroes++;
                
                return sum;
            });

        return zeroes.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var zeroes = 0;

        // var xxx = _input
        //     .Select(line => (int.Parse(line[1..]), line[0] switch
        //     {
        //         'L' => -1,
        //         _ => 1
        //     }))
        //     .Prepend((50, 1))
        //     .Aggregate((a, b) =>
        //     {
        //         var sum = a.Item1 + (b.Item1 % 100) * b.Item2;
        //
        //         var rotations = b.Item1 / 100;
        //         if (a.Item1 != 0 && (sum <= 0 || sum >= 100)) rotations++;
        //         
        //         if (sum < 0) sum += 100;
        //         
        //         //Console.WriteLine(rotations);
        //         zeroes += rotations;
        //
        //         return (sum, 1);
        //     });

        // var value = 50;
        // var xxx = _input
        //     .Select(line => (int.Parse(line[1..]), line[0] switch
        //     {
        //         'L' => -1,
        //         _ => 1
        //     }));
        //
        // foreach (var next in xxx)
        // {
        //     var i = 0;
        //     while (i++ < next.Item1)
        //     {
        //         value += next.Item2;
        //         if (value == 0 || value == 100) zeroes++;
        //         if (value < 0) value += 100;
        //         else if (value > 99) value -= 100;
        //     }
        // }
        
        //(50, -20)  0
        //(50, -50)  1
        //(50, -100) 1
        //(50, -200) 2
        //(50, -120) 2
        
        // dodatnie -> (a + b) / 100
        // ujemne - 
        //        | a > |b| -> 0
        //        | a == |b| -> 1
        //        | a < |b| -> (0 - a + b) / 100
        
        var xxx = _input
            .Select(line => (int.Parse(line[1..]), line[0] switch
            {
                'L' => -1,
                _ => 1
            }))
            .Prepend((50, 1))
            .Aggregate((a, b) =>
            {
                var sum = a.Item1 + (b.Item1 * b.Item2);
                while (sum < 0) sum += 100;
                sum %= 100;

                var rotations = b.Item2 switch
                {
                    <0 => (a.Item1, b.Item1) switch
                    {
                        { Item1: var x, Item2: var y } when x == y => 1,
                        { Item1: var x, Item2: var y } when x < y => (-100 + x - y) / -100,
                        _ => 0,
                    },
                    _ => (a.Item1 + b.Item1) / 100,
                };

                if (a.Item1 == 0 && b.Item2 < 0 && rotations > 0) rotations--;
                
                Console.WriteLine($"{sum}, {rotations}");
                zeroes += rotations;
        
                return (sum, 1);
            });

        return zeroes.ToString();
    }
}