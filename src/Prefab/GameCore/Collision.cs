using System;
namespace GameCore;

using System.Numerics;

public readonly record struct CollisionResult(int Overlaps, long Checks);

public static class Collision
{
    public static CollisionResult BruteForce(Vector2[] pos, float radius)
    {
        float hit = 2 * radius;
        int overlaps = 0;
        long checks = 0;
        for (int i = 0; i < pos.Length; i++)
        {
            for (int j = i + 1; j < pos.Length; j++)
            {
                checks++;
                if (Vector2.DistanceSquared(pos[i], pos[j]) < hit * hit)
                {
                    overlaps++;
                }
            }
        }
        return new(overlaps, checks);
    }

    public static CollisionResult Grid(Vector2[] pos, float radius)
    {
        float cellSize = 2 * radius;
        float hitSq = cellSize * cellSize;
        var cells = new Dictionary<(int, int), List<int>>();
        for (int i = 0; i < pos.Length; i++)
        {
            var key = ((int)MathF.Floor(pos[i].X / cellSize), (int)MathF.Floor(pos[i].Y / cellSize));
            if (!cells.TryGetValue(key, out var list))
            {
                cells[key] = list = new List<int>();
                list.Add(i);
            }
        }
        int overlaps = 0;
        long checks = 0;
        foreach (var (key, list) in cells)
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (!cells.TryGetValue((key.Item1 + dx, key.Item2 + dy), out var other))
                        continue;
                    foreach (int i in list)
                    {

                        foreach (int j in other)
                        {

                            if (i >= j) continue;
                            checks++;
                            if (Vector2.DistanceSquared(pos[i], pos[j]) < hitSq)
                            {
                                overlaps++;
                            }
                        }
                    }
                }
            }
        }
        return new(overlaps, checks);
    }
}
