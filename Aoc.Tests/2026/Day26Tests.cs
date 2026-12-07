using AdventOfCode2026;
using FluentAssertions;


namespace Aoc.Tests._2026;

public class Day26Tests
{
    Day26 sut = new();

    string input = @"";

    [Fact]
    public async Task Solve01Test01()
    {
        var result = await sut.SolveFirstPart(input.Split('\n'));
        result.Should().BeEquivalentTo("0");
    }


    [Fact]
    public async Task Solve02Test01()
    {
        var result = await sut.SolveSecondPart(input.Split('\n'));
        result.Should().BeEquivalentTo("0");
    }
}
