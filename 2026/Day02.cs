namespace AoC._2026;

/*
Initial

| Method | Mean     | Error     | StdDev    | Gen0   | Allocated |
|------- |---------:|----------:|----------:|-------:|----------:|
| Part1  | 5.174 us | 0.0301 us | 0.0235 us |      - |      24 B |
| Part2  | 5.477 us | 0.0196 us | 0.0174 us | 0.1450 |    1224 B |

Optimised out redundant IndexOf, Part 2 redo
| Method | Mean         | Error      | StdDev     | Gen0   | Allocated |
|------- |-------------:|-----------:|-----------:|-------:|----------:|
| Part1  | 2,616.856 ns | 16.8653 ns | 14.0833 ns |      - |      24 B |
| Part2  |     4.482 ns |  0.0691 ns |  0.0613 ns | 0.0029 |      24 B |

Part 1: Lookup table
| Method | Mean       | Error     | StdDev    | Gen0   | Allocated |
|------- |-----------:|----------:|----------:|-------:|----------:|
| Part1  | 705.439 ns | 9.0502 ns | 8.4656 ns | 0.0029 |      24 B |
| Part2  |   4.614 ns | 0.0846 ns | 0.0750 ns | 0.0029 |      24 B |

Part 1: Distance lookup
| Method | Mean       | Error     | StdDev    | Gen0   | Allocated |
|------- |-----------:|----------:|----------:|-------:|----------:|
| Part1  | 552.068 ns | 5.1879 ns | 4.3321 ns | 0.0029 |      24 B |
| Part2  |   4.509 ns | 0.0894 ns | 0.0698 ns | 0.0029 |      24 B |
*/

public class Day02 : AdventBase
{
    const string colors = "roygbv";

    protected override object Part1Impl()
    {
        int distance = 0;
        int currentIdx = 0;

        ReadOnlySpan<byte> indexLookup = [
            4, // 'b'
            0, 0, 0, 0,
            3, // 'g' (103)
            0, 0, 0, 0, 0, 0, 0,
            1, // 'o' (111)
            0, 0,
            0, // 'r' (114)
            0, 0, 0,
            5, // 'v' (118)
            0, 0,
            2, // 'y' (121)
        ];

        ReadOnlySpan<byte> distanceLookup = [
            // 32 elements per sub-lookup
            // r -> .
            4, // 'b'
            4, 0, 0, 0,
            3, // 'g' (103)
            3, 0, 0, 0, 0, 0, 0,
            1, // 'o' (111)
            1, 0,
            6, // 'r' (114)
            0, 0, 0,
            5, // 'v' (118)
            5, 0,
            2, // 'y' (121)
            2, 0, 0, 0, 0, 0, 0, 0,

            // o -> .
            3, // 'b'
            4, 0, 0, 0,
            2, // 'g' (103)
            3, 0, 0, 0, 0, 0, 0,
            6, // 'o' (111)
            1, 0,
            5, // 'r' (114)
            0, 0, 0,
            4, // 'v' (118)
            5, 0,
            1, // 'y' (121)
            2, 0, 0, 0, 0, 0, 0, 0,

            // y -> .
            2, // 'b'
            4, 0, 0, 0,
            1, // 'g' (103)
            3, 0, 0, 0, 0, 0, 0,
            5, // 'o' (111)
            1, 0,
            4, // 'r' (114)
            0, 0, 0,
            3, // 'v' (118)
            5, 0,
            6, // 'y' (121)
            2, 0, 0, 0, 0, 0, 0, 0,

            // g -> .
            1, // 'b'
            4, 0, 0, 0,
            6, // 'g' (103)
            3, 0, 0, 0, 0, 0, 0,
            4, // 'o' (111)
            1, 0,
            3, // 'r' (114)
            0, 0, 0,
            2, // 'v' (118)
            5, 0,
            5, // 'y' (121)
            2, 0, 0, 0, 0, 0, 0, 0,

            // b -> .
            6, // 'b'
            4, 0, 0, 0,
            5, // 'g' (103)
            3, 0, 0, 0, 0, 0, 0,
            3, // 'o' (111)
            1, 0,
            2, // 'r' (114)
            0, 0, 0,
            1, // 'v' (118)
            5, 0,
            4, // 'y' (121)
            2, 0, 0, 0, 0, 0, 0, 0,

            // v -> .
            5, // 'b'
            4, 0, 0, 0,
            4, // 'g' (103)
            3, 0, 0, 0, 0, 0, 0,
            2, // 'o' (111)
            1, 0,
            1, // 'r' (114)
            0, 0, 0,
            6, // 'v' (118)
            5, 0,
            3, // 'y' (121)
            2, 0, 0, 0, 0, 0, 0, 0,
        ];

        foreach (var next in Input.TextU8)
        {
            /*
            Somehow significantly slower desprite 1 less bound check, incredible.
            var idx = next - 'b' + currentIdx * 32;
            if ((uint)idx < (uint)(distanceLookup.Length - 1))
            {
                distance += distanceLookup[idx];
                currentIdx = distanceLookup[idx + 1];
            }
            */
            
            distance += distanceLookup[next - 'b' + currentIdx * 32];
            currentIdx = indexLookup[next - 'b'];
        }

        return distance; // 3798
    }

    protected override object Part2Impl()
    {
        // 6313
        // This is valid because:
        // a) All non-first occurences of a given color will give 6 distance.
        // b) Assuming all colors are present, all first occurences of a non-red color will give 5 distance (1 cost) - so 5 cost.
        // c) If one of the colors is absent (like 'b' in my input), we don't have the 1 cost penalty of switching to that color,
        //    but have to pay an additional 1 cost penalty to switch to a different color that will be closer (like from v -> g gives 4 distance <=> 2 cost).
        //    In total, this balances out to the same cost of 1 per possible color type.
        //    This remains true even if more colors are absent.
        return Input.TextU8.Length * 6 - "roygbv".Length + 1;
    }
}
