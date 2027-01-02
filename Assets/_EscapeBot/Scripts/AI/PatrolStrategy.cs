using System.Collections.Generic;
using UnityEngine;

// Recorre una ruta fija de puntos. Si la ruta es circular, después del último
// punto va al primero; si no, da la vuelta y la recorre al revés.
public class PatrolStrategy : IEnemyStrategy
{
    private readonly IReadOnlyList<Vector2Int> route;
    private readonly bool loop;
    private int index;
    private int step = 1;   // +1 hacia delante, -1 hacia atrás

    // Punto de la ruta al que va ahora
    public Vector2Int Target => route[index];

    public PatrolStrategy(IReadOnlyList<Vector2Int> route, bool loop)
    {
        this.route = route;
        this.loop = loop;
    }

    public GridAction Decide(DroneModel drone, SimulationContext ctx)
    {
        if (drone.Position == Target) Advance();
        return PathfindingService.NextStep(ctx.Board, drone.Position, Target);
    }

    private void Advance()
    {
        if (route.Count < 2) return;   // dron que vigila sin moverse

        if (loop)
        {
            index = (index + 1) % route.Count;
            return;
        }

        bool atEnd = index + step < 0 || index + step >= route.Count;
        if (atEnd) step = -step;
        index += step;
    }
}
