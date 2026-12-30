// Patrón Command: cada instrucción del jugador es un objeto que se puede
// guardar en una lista y ejecutar más tarde, paso a paso.
public interface ICommand
{
    string Name { get; }   // texto que se ve en la interfaz
    CommandResult Apply(RobotModel robot, BoardModel board);
}
