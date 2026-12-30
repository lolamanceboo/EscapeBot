public class TurnLeftCommand : ICommand
{
    public string Name => "Girar izquierda";

    public CommandResult Apply(RobotModel robot, BoardModel board)
    {
        robot.Rotate(false);
        return CommandResult.Turned;
    }
}
