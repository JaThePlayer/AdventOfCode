using System.Runtime.InteropServices;

namespace AoC._2026;

/*
Initial
| Method | Mean        | Error     | StdDev    | Allocated |
|------- |------------:|----------:|----------:|----------:|
| Part1  |    85.42 us |  1.277 us |  1.194 us |      24 B |
| Part2  | 3,881.88 us | 17.428 us | 16.302 us |         - |

Part 1: treesThisRow, Part 2: trees list
| Method | Mean        | Error    | StdDev   | Gen0   | Allocated |
|------- |------------:|---------:|---------:|-------:|----------:|
| Part1  |    10.75 us | 0.134 us | 0.126 us | 0.0458 |     392 B |
| Part2  | 1,576.40 us | 6.068 us | 5.067 us | 3.9063 |   33034 B |
*/
public class Day03 : AdventBase
{
    protected override object Part1Impl()
    {
        var map = Input.Create2DMap();
        var result = 0;

        List<int> treesThisRow = [];
        for (int y = 0; y < map.Height; y++)
        {
            var row = map.GetRowSpan(y)[..^1]; // ^1 as we want to skip the newline char.
            treesThisRow.Clear();

            int startX = row.IndexOf((byte)'#');
            treesThisRow.Add(startX);
            while (true)
            {
                var nextOffset = row[(startX + 1)..].IndexOf((byte)'#');
                if (nextOffset < 0)
                    break;
                startX += nextOffset + 1;
                treesThisRow.Add(startX);
            }

            var treesThisRowSpan = CollectionsMarshal.AsSpan(treesThisRow);
            for (int i = 0; i < treesThisRowSpan.Length - 1; i++)
            {
                var x = treesThisRowSpan[i];
                for (int j = i + 1; j < treesThisRowSpan.Length; j++)
                {
                    var w = treesThisRowSpan[j] - x;
                    if (y + w >= map.Height)
                        break;
                    var otherRow = map.GetRowSpan(y + w);
                    
                    if (otherRow[x] == '#' && otherRow[x + w] == '#')
                    { 
                        result++;
                    }
                }
            }
        }

        // 309
        return result;
    }

    protected override object Part2Impl()
    {
        var map = Input.Create2DMap();
        var result = 0;

        List<(int y, int x)> trees = [];
        for (int y = 0; y < map.Height; y++)
        {
            var row = map.GetRowSpan(y)[..^1]; // ^1 as we want to skip the newline char.

            int startX = row.IndexOf((byte)'#');
            if (startX < 0)
                continue;
            trees.Add((y, startX));
            while (true)
            {
                var nextOffset = row[(startX + 1)..].IndexOf((byte)'#');
                if (nextOffset < 0)
                    break;
                startX += nextOffset + 1;
                trees.Add((y, startX));
            }
        }

        var treesSpan = CollectionsMarshal.AsSpan(trees);
        for (int i = 0; i < treesSpan.Length - 1; i++)
        {
            var (y, x) = treesSpan[i];
            for (int j = i + 1; j < treesSpan.Length; j++)
            {
                var (y2, x2) = treesSpan[j];

                var w = x2 - x;
                if (w < 1)
                    continue;
                var h = y2 - y;

                if (map.SafeCheckEqual(y + w, x - h, '#') && map.SafeCheckEqual(y + w + h, x + w - h, '#'))
                    result++;
            }
        }

        // 1321
        return result;
    }
}
