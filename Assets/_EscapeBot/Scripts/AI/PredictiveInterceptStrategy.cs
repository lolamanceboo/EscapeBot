using System.Collections.Generic;
using UnityEngine;

// Lee las siguientes instrucciones del jugador, calcula por dónde va a pasar
// el robot y va a la primera casilla a la que llega a tiempo de cortarle el paso.
public class PredictiveInterceptStrategy : IEnemyStrategy
{
    private const int CommandsAhead = 3;

    public GridAction Decide(DroneModel drone, SimulationContext ctx)
    {
        List<Vector2Int> future = PredictRobot(ctx);

        for (int turns = 0; turns < future.Count; turns++)
        {
            List<Vector2Int> path = PathfindingService.FindPath(ctx.Board, drone.Position, future[turns]);
            if (path == null) continue;

            // Casillas que puede recorrer el dron hasta ese turno, contando este
            int reach = turns / drone.TurnsPerMove + 1;
            if (path.Count <= reach)
                return PathfindingService.NextStep(ctx.Board, drone.Position, future[turns]);
        }

        // No llega a tiempo a ninguna: va hacia la última posición prevista
        return PathfindingService.NextStep(ctx.Board, drone.Position, future[future.Count - 1]);
    }

    // Dónde estará el robot dentro de 0, 1, 2 y 3 turnos.
    // Se prueba con una copia del robot para no mover el de verdad.
    private static List<Vector2Int> PredictRobot(SimulationContext ctx)
    {
        RobotModel ghost = new RobotModel(ctx.Robot.Position, ctx.Robot.Facing);
        List<Vector2Int> positions = new List<Vector2Int> { ghost.Position };

        foreach (ICommand command in ctx.VisibleCommands(CommandsAhead))
        {
            // Activar no mueve al robot y sí cambiaría el tablero real, así que no se aplica
            if (!(command is ActivateCommand)) command.Apply(ghost, ctx.Board);
            positions.Add(ghost.Position);
        }
        return positions;
    }
}
