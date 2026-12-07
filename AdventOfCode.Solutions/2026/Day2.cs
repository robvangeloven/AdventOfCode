namespace AdventOfCode.Solutions._2026;

using System.Collections.Generic;
using AdventOfCode.Attributes;

[AdventOfCodeDay(2026, 2)]
internal class DayX : IAdventOfCodeDay
{
    private char[] _input = [];

    public async Task Setup(string puzzleInput)
    {
        _input = puzzleInput.ToCharArray();
    }

    private int RunRobot(IEnumerable<char> input)
    {
        var answer = 0;
        
        char[] pattern = ['r', 'o', 'y', 'g', 'b', 'v'];
        var patternIndex = 0;

        foreach (var instruction in input)
        {
            var nextPattern = pattern.IndexOf(instruction);
            var moves = nextPattern - patternIndex;

            answer += moves switch
            {
                0 => pattern.Length,
                < 0 => pattern.Length + moves,
                _ => moves,
            };

            patternIndex = nextPattern;
        }
        
        return answer;
    }

    public async Task<string> SolvePart1()
    {
        var answer = 0;

        answer = RunRobot(_input);
        
        return $"{answer}";
    }

    public async Task<string> SolvePart2()
    {
        var answer = 0;

        var input = _input
            .OrderByDescending(x => x == 'r')
            .ThenByDescending(x => x == 'v')
            .ThenByDescending(x => x == 'b')
            .ThenByDescending(x => x == 'g')
            .ThenByDescending(x => x == 'y')
            .ThenByDescending(x => x == '0');

        answer = RunRobot(input);

        return $"{answer}";
    }
}
