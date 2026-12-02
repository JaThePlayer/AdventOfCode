namespace AoC._2026;

/*
Initial

| Method | Mean     | Error     | StdDev    | Gen0   | Allocated |
|------- |---------:|----------:|----------:|-------:|----------:|
| Part1  | 5.174 us | 0.0301 us | 0.0235 us |      - |      24 B |
| Part2  | 5.477 us | 0.0196 us | 0.0174 us | 0.1450 |    1224 B |
*/

public class Day02 : AdventBase
{
    const string colors = "roygbv";

    private static int DistanceBetweenColors(char a, char b)
    {
        var ci = colors.IndexOf(a);
        var ni = colors.IndexOf(b);
        if (ni > ci)
            return ni - ci;
        
        return colors.Length - ci + ni;
    }

    protected override object Part1Impl()
    {
        var input = Input.Text;
        int distance = 0;
        int n = colors.Length;

        foreach (var next in input)
        {
            char current = colors[distance % n];
            distance += DistanceBetweenColors(current, next);
        }

        return distance; // 3798
    }

    protected override object Part2Impl()
    {
        var input = Input.Text;
        int n = colors.Length;
        int distance = 0;

        var instructionCounts = input.CountBy(c => c).ToDictionary();

        distance += 6 * instructionCounts['r'];
        instructionCounts.Remove('r');

        var currType = 'r';
        while (instructionCounts.Count != 0)
        {
            var (nextType, amt) = instructionCounts.MaxBy(kv => DistanceBetweenColors(currType, kv.Key));
            distance += DistanceBetweenColors(currType, nextType);
            distance += 6 * (amt - 1);
            instructionCounts.Remove(nextType);
            currType = nextType;
        } 

        return distance; // 6313
    }
}
