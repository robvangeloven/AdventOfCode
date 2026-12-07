namespace AdventOfCode.Solutions._2026;

using Attributes;

[AdventOfCodeDay(2026, 2)]
internal class Day2 : IAdventOfCodeDay
{
    private char[] _input = [];
    private const string _pattern = "roygbv";

    public Task Setup(string puzzleInput)
    {
        _input = puzzleInput.ToCharArray();
        
        return Task.CompletedTask;
    }
    
    public Task<string> SolvePart1()
    {
        var answer = 0;

        var patternIndex = 0;

        foreach (var instruction in _input)
        {
            var nextPattern = _pattern.IndexOf(instruction);
            var moves = nextPattern - patternIndex;

            answer += moves <= 0 ? _pattern.Length + moves : moves;

            patternIndex = nextPattern;
        }
        
        return Task.FromResult($"{answer}");
    }

    public Task<string> SolvePart2()
    {
        const string sortPattern = "rvbgyo";

        var answer = _input
            .CountBy(x => x)
            .OrderBy(x => sortPattern.IndexOf(x.Key))
            .Aggregate(
                (Position: 0, Total: 0),
                (acc, run) =>
                {
                    var nextPatternIndex = _pattern.IndexOf(run.Key);
                    var moves = nextPatternIndex - acc.Position;
                    
                    moves = moves <= 0 ? _pattern.Length + moves : moves;

                    acc.Total += moves + ((run.Value - 1) * _pattern.Length);
                    acc.Position = nextPatternIndex;
                    
                    return acc;
                },
                acc => acc.Total);
        
        return Task.FromResult($"{answer}");
    }
}
