// Activa la casilla objetivo en la que está el robot. En otra casilla no hace nada.
public class ActivateCommand : ICommand
{
    public string Name => "Activar";

    public CommandResult Apply(RobotModel robot, BoardModel board)
    {
        CellModel cell = board.GetCell(robot.Position);
        return cell.Activate() ? CommandResult.Activated : CommandResult.Nothing;
    }
}
