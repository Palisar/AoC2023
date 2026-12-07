using System.Reflection.Metadata;
using AoCHelper;

namespace AdventOfCode2026;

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
        var dict = CreateDictionary(input);
        var ordered = dict.OrderByDescending(x => x.Value).Take(3).ToList();

        var total = 0;
        foreach (var keyValuePair in ordered)
        {
            if (total == 0)
            {
                total = int.Parse(keyValuePair.Key);
                continue;
            }
            total *=  int.Parse(keyValuePair.Key);
        }
        return ValueTask.FromResult($"{total}");
    }


    public ValueTask<string> SolveSecondPart(string[] input)
    {
        var dict = CreateDictionary(input);
        var ordered = dict.OrderByDescending(x => x.Value).TakeLast(3).ToList();

        var total = 0;
        foreach (var keyValuePair in ordered)
        {
            if (total == 0)
            {
                total = int.Parse(keyValuePair.Key);
                continue;
            }
            total *=  int.Parse(keyValuePair.Key);
        }
        return ValueTask.FromResult($"{total}");
    }

    private Dictionary<string, int> CreateDictionary(string[] input)
    {
        var dict = new Dictionary<string, int>();

        for (int i = 0; i < input.Length; i++)
        {
            if (dict.ContainsKey(input[i]))
                dict[input[i]]++;
            else
                dict.Add(input[i], 1);
        }

        return dict;
    }
}