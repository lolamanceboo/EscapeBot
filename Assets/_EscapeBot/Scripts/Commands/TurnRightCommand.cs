public class TurnRightCommand : ICommand
{
    public string Name => "Girar derecha";

    public CommandResult Apply(RobotModel robot, BoardModel board)
    {
        robot.Rotate(true);
        return CommandResult.Turned;
    }
}
