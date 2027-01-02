// Va por el camino más corto a la última casilla donde vio al robot.
// Mientras lo está viendo, esa casilla es justo donde está el robot.
public class ChaseStrategy : IEnemyStrategy
{
    public GridAction Decide(DroneModel drone, SimulationContext ctx)
    {
        return PathfindingService.NextStep(ctx.Board, drone.Position, drone.LastSeen);
    }
}
