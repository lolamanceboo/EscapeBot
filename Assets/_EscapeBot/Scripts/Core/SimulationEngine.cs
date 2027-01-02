using System.Collections.Generic;
using UnityEngine;

// Motor de turnos. Un Step() = un turno completo:
// 1. el robot ejecuta su siguiente instrucción (si se sale del tablero, pierde)
// 2. cada dron percibe, decide y se mueve como mucho una casilla
// 3. se comprueban las capturas
// 4. si el robot está en un láser encendido, pierde
// 5. si no, se comprueba victoria o fin de instrucciones
public class SimulationEngine
{
    private readonly SimulationContext context;

    public int Tick { get; private set; }

    public SimulationEngine(SimulationContext context)
    {
        this.context = context;
    }

    public TickResult Step()
    {
        Tick++;
        RobotModel robot = context.Robot;
        BoardModel board = context.Board;

        // 1. Robot
        Vector2Int robotBefore = robot.Position;
        ICommand command = context.Queue.Next();
        if (command != null)
        {
            CommandResult result = command.Apply(robot, board);
            if (result == CommandResult.Moved) GameEvents.OnRobotMoved?.Invoke(robot.Position);
            else if (result == CommandResult.Turned) GameEvents.OnRobotRotated?.Invoke(robot.Facing);
            else if (result == CommandResult.Blocked) GameEvents.OnRobotBlocked?.Invoke();
            else if (result == CommandResult.Activated) GameEvents.OnObjectiveActivated?.Invoke(robot.Position);
            else if (result == CommandResult.Fell)
            {
                GameEvents.OnRobotFell?.Invoke();
                GameEvents.OnLevelLost?.Invoke("¡Te has caído del tablero!");
                return TickResult.Defeat;
            }
        }

        // 2. Drones (guardamos dónde estaban para detectar cruces)
        List<Vector2Int> dronesBefore = new List<Vector2Int>();
        foreach (DroneModel drone in context.Drones)
        {
            dronesBefore.Add(drone.Position);
            drone.Perceive(context);
            GridAction action = drone.Act(context);

            if (action != GridAction.Stay)
            {
                Vector2Int target = drone.Position + action.ToVector();
                if (board.IsWalkable(target))
                {
                    drone.MoveTo(target);
                    GameEvents.OnDroneMoved?.Invoke(drone);
                }
            }
        }

        GameEvents.OnTick?.Invoke(Tick);

        // 3. Capturas
        if (ResolveCaptures(robotBefore, dronesBefore))
        {
            GameEvents.OnRobotCaptured?.Invoke();
            return TickResult.Defeat;
        }

        // 4. Láser: si el robot está en un láser encendido, pierde
        bool onLaser = board.GetCell(robot.Position).Type == CellType.Laser;
        if (onLaser && BoardModel.IsLaserOn(Tick))
        {
            GameEvents.OnRobotBurned?.Invoke();
            GameEvents.OnLevelLost?.Invoke("¡Te ha alcanzado el láser!");
            return TickResult.Defeat;
        }

        // 5. Fin de partida
        return CheckEndOfGame();
    }

    // Captura si acaban en la misma casilla, si se cruzan (intercambian posiciones)
    // o si el robot entra en la zona de visión de un patrullero
    private bool ResolveCaptures(Vector2Int robotBefore, List<Vector2Int> dronesBefore)
    {
        Vector2Int robotNow = context.Robot.Position;
        for (int i = 0; i < context.Drones.Count; i++)
        {
            Vector2Int droneNow = context.Drones[i].Position;
            if (droneNow == robotNow) return true;
            if (droneNow == robotBefore && dronesBefore[i] == robotNow) return true;
            if (context.Drones[i].CapturesBySight(context)) return true;
        }
        return false;
    }

    private TickResult CheckEndOfGame()
    {
        bool allObjectives = context.Board.PendingObjectives() == 0;
        bool onExit = context.Robot.Position == context.Board.ExitPosition;

        if (allObjectives && onExit)
        {
            GameEvents.OnLevelWon?.Invoke(Tick);
            return TickResult.Victory;
        }

        if (context.Queue.IsFinished)
        {
            GameEvents.OnLevelLost?.Invoke("Te has quedado sin instrucciones");
            return TickResult.Defeat;
        }

        return TickResult.Continue;
    }
}
