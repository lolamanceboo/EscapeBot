// El robot no se mueve, pero los drones sí
public class WaitCommand : ICommand
{
    public string Name => "Esperar";

    public CommandResult Apply(RobotModel robot, BoardModel board)
    {
        return CommandResult.Waited;
    }
}
