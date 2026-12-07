using AdventOfCode2025;
using FluentAssertions;


namespace Aoc.Tests._2025;

public class Day01Tests
{
    Day01 sut = new();

    string input = @"L68
L30
R48
L5
R60
L55
L1
L99
R14
L82";

    [Fact]
    public async Task Solve01Test01()
    {
        var result = await sut.SolveFirstPart(input.Split('\n'));
        result.Should().BeEquivalentTo("3");
    }

    [Theory]
    [InlineData(68, 82 )]
    [InlineData(50, 0 )]
    [InlineData(51, 99 )]
    public async Task RotateLeft(int steps, int expected)
    {
        var safe = new Day01.Safe();
        safe.RotateLeft(steps);
            
        safe.Dial.Should().Be(expected);

    }

    [Theory]
    [InlineData(49, 99)]
    [InlineData(50, 0)]
    [InlineData(51, 1)]
    public async Task RotateRight(int steps, int expected)
    {
        var safe = new Day01.Safe();
        safe.RotateRight(steps);
        
        safe.Dial.Should().Be(expected);
    }


    [Fact]
    public async Task Solve02Test01()
    {
        var result = await sut.SolveSecondPart(input.Split('\n'));
        result.Should().BeEquivalentTo("6");
    }
    
    [Theory]
    [InlineData(50, 1 )]
    [InlineData(100, 1 )]
    [InlineData(1000, 10 )]
    [InlineData(51, 1 )]
    [InlineData(49, 0 )]
    public async Task LargeRotationLeft(int steps, int expected)
    {
        var safe = new Day01.Safe();
        safe.RotateLeft(steps);
        safe.ZeroClicks.Should().Be(expected);
    }

    [Theory]
    [InlineData(50, 0 )]
    [InlineData(100, 1 )]
    [InlineData(1000, 10 )]
    [InlineData(51, 0 )]
    public async Task ZeroToLeftToNumber(int steps, int expected)
    {
        var safe = new Day01.Safe();
        safe.Dial = 0;
        safe.RotateLeft(steps);
        safe.ZeroClicks.Should().Be(expected);
    }
}