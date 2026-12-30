// Avanzar una casilla hacia donde mira. Si hay pared o borde, no se mueve (pierde el turno).
public class MoveForwardCommand : ICommand
{
    public string Name => "Avanzar";

    public CommandResult Apply(RobotModel robot, BoardModel board)
    {
        var target = robot.Position + robot.Facing.ToVector();
        if (!board.IsWalkable(target)) return CommandResult.Blocked;

        robot.MoveTo(target);
        return CommandResult.Moved;
    }
}
