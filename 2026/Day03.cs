using System.Runtime.InteropServices;
using CommunityToolkit.HighPerformance;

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

Part 2: treesPerColumn, use `byte` in all storages
| Method | Mean     | Error     | StdDev    | Gen0   | Allocated |
|------- |---------:|----------:|----------:|-------:|----------:|
| Part2  | 1.171 ms | 0.0021 ms | 0.0019 ms | 1.9531 |  29.09 KB |

// Part 2 micro-opts
| Method | Mean        | Error    | StdDev   | Gen0   | Allocated |
|------- |------------:|---------:|---------:|-------:|----------:|
| Part1  |    10.71 us | 0.156 us | 0.146 us | 0.0458 |     392 B |
| Part2  | 1,026.87 us | 5.585 us | 4.663 us | 1.9531 |   29778 B |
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

    private void ParsePart2Input(ReadOnlySpan2D<byte> map, List<(byte y, byte x)> trees, List<byte>[] treesPerColumn)
    {
        for (int y = 0; y < map.Height; y++)
        {
            var row = map.GetRowSpan(y)[..^1]; // ^1 as we want to skip the newline char.

            int startX = row.IndexOf((byte)'#');
            if (startX < 0)
                continue;
            trees.Add(((byte)y, (byte)startX));
            ref var columnInfo = ref treesPerColumn[startX];
            columnInfo ??= new(map.Height);
            columnInfo.Add((byte)y);

            while (true)
            {
                var nextOffset = row[(startX + 1)..].IndexOf((byte)'#');
                if (nextOffset < 0)
                    break;
                startX += nextOffset + 1;
                trees.Add(((byte)y, (byte)startX));
                columnInfo = ref treesPerColumn[startX]!;
                columnInfo ??= [];
                columnInfo.Add((byte)y);
            }
        }
    }

    protected override object Part2Impl()
    {
        var map = Input.Create2DMap();
        var result = 0;

        List<(byte y, byte x)> trees = new((int)map.Length / 4);
        List<byte>[] treesPerColumn = new List<byte>[map.Width - 1];
        ParsePart2Input(map, trees, treesPerColumn);

        foreach (var (y, x) in CollectionsMarshal.AsSpan(trees))
        {
            var row = y + 1;
            for (int x2 = x + 1; x2 < treesPerColumn.Length && row < map.Height; x2++, row++)
            {
                var rowSpan = map.GetRowSpan(row);
                var col = CollectionsMarshal.AsSpan(treesPerColumn[x2]);

                for (int colIdx = col.Length - 1; colIdx >= 0; colIdx--)
                {
                    var h = col[colIdx] - y;
                    if (h < 0)
                        break;

                    if (rowSpan.SafeCheckEqual(x - h, (byte)'#') && map.SafeCheckEqual(row + h, x2 - h, '#'))
                        result++;
                }
            }
        }

        // 1321
        return result;
    }
}
