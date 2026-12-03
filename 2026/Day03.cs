namespace AoC._2026;

/*
Initial
| Method | Mean        | Error     | StdDev    | Allocated |
|------- |------------:|----------:|----------:|----------:|
| Part1  |    85.42 us |  1.277 us |  1.194 us |      24 B |
| Part2  | 3,881.88 us | 17.428 us | 16.302 us |         - |
*/
public class Day03 : AdventBase
{
    protected override object Part1Impl()
    {
        var map = Input.Create2DMap();
        var result = 0;

        for (int x = 0; x < map.Width; x++)
        {
            for (int y = 0; y < map.Height; y++)
            {
                var cur = map[y, x];
                if (cur != '#')
                    continue;

                var w = 0;
                while (true)
                {
                    w++;
                    if (x + w >= map.Width || y + w >= map.Height)
                        break;

                    if (map[y, x + w] != '#' || map[y + w, x] != '#' || map[y + w, x + w] != '#')
                        continue;
                    result++;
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

        for (int x = 0; x < map.Width; x++)
        {
            for (int y = 0; y < map.Height; y++)
            {
                var cur = map[y, x];
                if (cur != '#')
                    continue;

                var w = 0;
                while (true)
                {
                    w++;

                    if (x + w >= map.Width)
                        break;
                    
                    var h = -1;
                    while (true)
                    {
                        h++;

                        if (y + h >= map.Height || y + w >= map.Height || unchecked((uint)(x - h)) >= map.Width || y + w + h >= map.Height || unchecked((uint)(x + w - h)) >= map.Width)
                            break;

                        if (map[y + h, x + w] != '#' || map[y + w, x - h] != '#' || map[y + w + h, x + w - h] != '#')
                            continue;
                        result++;
                    }
                }
            }
        }

        // 1321
        return result;
    }
}
