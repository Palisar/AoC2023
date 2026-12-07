using AoCHelper;

namespace AdventOfCode2025;

public class Day01 : BaseDay
{
    private readonly string[] _input;
    private readonly string[] _inputLines;

    public Day01()
    {
        _input = File.ReadAllLines(InputFilePath);
        _inputLines = _input;
    }

    public override ValueTask<string> Solve_1() => SolveFirstPart(_inputLines);

    public override ValueTask<string> Solve_2() => SolveSecondPart(_inputLines);


    public ValueTask<string> SolveFirstPart(string[] input)
    {
        var safe = new Safe();
        var zeroCount = 0;
        for (var i = 0; i < input.Length; i++)
        {
            if (input[i].StartsWith("L"))
            {
                var dial = int.Parse(input[i].TrimStart('L'));
                safe.RotateLeft(dial);
            }
            else if (input[i].StartsWith("R"))
            {
                var dial = int.Parse(input[i].TrimStart('R'));
                safe.RotateRight(dial);
            }

            if (safe.Dial == 0)
                zeroCount++;
        }

        return ValueTask.FromResult($"{zeroCount}");
    }


    public ValueTask<string> SolveSecondPart(string[] input)
    {
        var safe = new Safe();
        var zeroCount = 0;
        for (var i = 0; i < input.Length; i++)
        {
            if (input[i].StartsWith("L"))
            {
                var dial = int.Parse(input[i].TrimStart('L'));
                safe.RotateLeft(dial);
            }
            else if (input[i].StartsWith("R"))
            {
                var dial = int.Parse(input[i].TrimStart('R'));
                safe.RotateRight(dial);
            }
        }

        return ValueTask.FromResult($"{safe.ZeroClicks}");
    }

    public class Safe
    {
        public int Dial { get; set; } = 50;
        public int ZeroClicks { get; set; } = 0;

        public void RotateLeft(int steps)
        {
            Dial -= steps;
            while (Dial < 0)
            {
                Dial += 100;
                ZeroClicks++;
            }

            Dial = Dial == 100 ? 0 : Dial;
        }

        public void RotateRight(int steps)
        {
            Dial += steps;
            while (Dial > 99)
            {
                Dial -= 100;
                ZeroClicks++;
            }
        }
    }
}