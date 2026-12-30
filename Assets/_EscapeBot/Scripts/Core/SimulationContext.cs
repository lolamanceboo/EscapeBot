using System.Collections.Generic;

// Todo lo que hay en una partida. Los drones lo reciben para "ver" el mundo,
// pero cada tipo solo debe consultar lo que le corresponde.
public class SimulationContext
{
    public BoardModel Board { get; }
    public RobotModel Robot { get; }
    public List<DroneModel> Drones { get; }
    public CommandQueue Queue { get; }

    public SimulationContext(BoardModel board, RobotModel robot, List<DroneModel> drones, CommandQueue queue)
    {
        Board = board;
        Robot = robot;
        Drones = drones;
        Queue = queue;
    }

    // Solo el Predictor puede usarlo: las k siguientes instrucciones del jugador
    public ICommand[] VisibleCommands(int k) => Queue.Peek(k);
}
