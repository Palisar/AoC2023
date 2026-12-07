using AdventOfCode2026;
using FluentAssertions;


namespace Aoc.Tests._2026;

public class Day01Tests
{
    Day01 sut = new();

    string input = @"57
57
55
57
76
78
57
45
43
78
43
76
43
78
57
45
57
76
43
43
76";

    [Fact]
    public async Task Solve01Test01()
    {
        var result = await sut.SolveFirstPart(input.Split('\n'));
        result.Should().BeEquivalentTo("186276");
    }


    [Fact]
    public async Task Solve02Test01()
    {
        var result = await sut.SolveSecondPart(input.Split('\n'));
        result.Should().BeEquivalentTo("193050");
    }
}
