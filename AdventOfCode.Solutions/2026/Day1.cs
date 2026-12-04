namespace AdventOfCode.Solutions._2026;

using System.Collections.Generic;
using AdventOfCode.Attributes;

[AdventOfCodeDay(2026, 1)]
internal class Day1 : IAdventOfCodeDay
{
    private IEnumerable<string> _input = [];

    public async Task Setup(string puzzleInput)
    {
        _input = puzzleInput.Split(Environment.NewLine);
    }

    public async Task<string> SolvePart1()
    {
        var answer  = _input
            .CountBy(x => x)
            .OrderByDescending(x => x.Value)
            .Take(3)
            .Aggregate(1, (product, x) => product * int.Parse(x.Key));
        
        return $"{answer}";
    }

    public async Task<string> SolvePart2()
    {
        var answer  = _input
            .CountBy(x => x)
            .OrderBy(x => x.Value)
            .Take(3)
            .Aggregate(1, (product, x) => product * int.Parse(x.Key));

        return $"{answer}";
    }
}
