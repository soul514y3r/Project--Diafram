using UnityEngine;
using System;
using System.Collections.Generic;

public static class AStarScript
{
    static readonly Vector2Int[] Dirs =
        { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down };

    struct PathNode
    {
        public int Cost;
        public Vector2Int pos;
    }

    static int Length(Vector2Int start, Vector2Int end)
        => Mathf.Abs(start.x - end.x) + Mathf.Abs(start.y - end.y);
    
    public static List<Vector2Int> FindPath(Vector2Int start, Vector2Int goal, Func<Vector2Int, bool> isWalkable, Func<Vector2Int, int> stepCost)
    {
        var best = new Dictionary<Vector2Int, PathNode>();
        var open = new List<Vector2Int>();
        var closed = new HashSet<Vector2Int>();

        best[start] = new PathNode { Cost = 0, pos = start };
        open.Add(start);

        while (open.Count > 0)
        {
            int bestIndex = 0;
            int bestTotal = int.MaxValue;
            for (int i = 0; i < open.Count; i++)
            {
                int Total = best[open[i]].Cost + Length(open[i], goal);
                if (Total < bestTotal) { bestTotal = Total; bestIndex = i; }
            }

            Vector2Int current = open[bestIndex];
            open.RemoveAt(bestIndex);

            if (current == goal) return StartStepping(best, start, goal);

            closed.Add(current);

            foreach (var dir in Dirs)
            {
                Vector2Int next = current + dir;
                if (closed.Contains(next) || !isWalkable(next)) continue;

                int newCost = best[current].Cost + stepCost(next);
                if (best.TryGetValue(next, out var rec) && newCost >= rec.Cost) continue;

                best[next] = new PathNode { Cost = newCost, pos = current };
                if (!open.Contains(next)) open.Add(next);
            }
        }
        return null;
    }
    static List<Vector2Int> StartStepping(
        Dictionary<Vector2Int, PathNode> best, Vector2Int start, Vector2Int goal)
    {
        var path = new List<Vector2Int>();
        var endpos = goal;
        while (endpos != start) { path.Add(endpos); endpos = best[endpos].pos; }
        path.Add(start);
        path.Reverse();
        return path;
    }

    }

