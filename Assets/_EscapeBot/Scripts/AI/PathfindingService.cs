using System.Collections.Generic;
using UnityEngine;

// Busca el camino más corto entre dos casillas con el algoritmo A*.
// Para cada casilla:
//   G = pasos dados desde el inicio
//   H = estimación de lo que falta (distancia Manhattan)
//   F = G + H, y siempre se explora antes la casilla con menor F
public static class PathfindingService
{
    // El orden es fijo: así, si hay empate, siempre se elige el mismo camino
    private static readonly GridAction[] Moves =
        { GridAction.North, GridAction.East, GridAction.South, GridAction.West };

    // Casillas del camino, sin la de inicio y con la de destino.
    // Devuelve null si no se puede llegar (y una lista vacía si ya está allí).
    public static List<Vector2Int> FindPath(BoardModel board, Vector2Int start, Vector2Int goal)
    {
        if (!board.IsWalkable(goal)) return null;

        List<Vector2Int> open = new List<Vector2Int> { start };             // pendientes de explorar
        HashSet<Vector2Int> closed = new HashSet<Vector2Int>();             // ya exploradas
        Dictionary<Vector2Int, int> g = new Dictionary<Vector2Int, int> { [start] = 0 };
        Dictionary<Vector2Int, Vector2Int> cameFrom = new Dictionary<Vector2Int, Vector2Int>();

        while (open.Count > 0)
        {
            Vector2Int current = TakeBest(open, g, goal);
            if (current == goal) return BuildPath(cameFrom, start, goal);
            closed.Add(current);

            foreach (GridAction move in Moves)
            {
                Vector2Int next = current + move.ToVector();
                if (!board.IsWalkable(next) || closed.Contains(next)) continue;

                int newG = g[current] + 1;   // moverse a una casilla vecina cuesta 1
                if (g.TryGetValue(next, out int oldG) && newG >= oldG) continue;

                g[next] = newG;
                cameFrom[next] = current;    // apuntamos por dónde hemos llegado
                if (!open.Contains(next)) open.Add(next);
            }
        }

        return null;
    }

    // Primer paso del camino hacia el destino (Stay si ya está allí o no hay camino)
    public static GridAction NextStep(BoardModel board, Vector2Int start, Vector2Int goal)
    {
        List<Vector2Int> path = FindPath(board, start, goal);
        if (path == null || path.Count == 0) return GridAction.Stay;

        foreach (GridAction move in Moves)
            if (start + move.ToVector() == path[0]) return move;
        return GridAction.Stay;
    }

    // Distancia Manhattan: pasos que harían falta si no hubiera paredes.
    // Nunca se pasa de la distancia real, y por eso A* encuentra el camino más corto.
    private static int Heuristic(Vector2Int a, Vector2Int b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }

    // Saca de la lista la casilla con menor F
    private static Vector2Int TakeBest(List<Vector2Int> open, Dictionary<Vector2Int, int> g, Vector2Int goal)
    {
        int best = 0;
        for (int i = 1; i < open.Count; i++)
        {
            int f = g[open[i]] + Heuristic(open[i], goal);
            int bestF = g[open[best]] + Heuristic(open[best], goal);
            if (f < bestF) best = i;
        }
        Vector2Int cell = open[best];
        open.RemoveAt(best);
        return cell;
    }

    // Va del destino al inicio siguiendo cameFrom y le da la vuelta
    private static List<Vector2Int> BuildPath(Dictionary<Vector2Int, Vector2Int> cameFrom, Vector2Int start, Vector2Int goal)
    {
        List<Vector2Int> path = new List<Vector2Int>();
        for (Vector2Int cell = goal; cell != start; cell = cameFrom[cell]) path.Add(cell);
        path.Reverse();
        return path;
    }
}
