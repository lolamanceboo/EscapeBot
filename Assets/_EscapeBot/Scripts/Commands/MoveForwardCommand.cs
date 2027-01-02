// Avanzar una casilla hacia donde mira.
// Si hay pared, no se mueve (pierde el turno). Si se sale del tablero, se cae.
public class MoveForwardCommand : ICommand
{
    public string Name => "Avanzar";

    public CommandResult Apply(RobotModel robot, BoardModel board)
    {
        var target = robot.Position + robot.Facing.ToVector();

        if (!board.IsInside(target))
        {
            robot.MoveTo(target);   // se sale del tablero
            return CommandResult.Fell;
        }
        if (!board.IsWalkable(target)) return CommandResult.Blocked;

        robot.MoveTo(target);
        return CommandResult.Moved;
    }
}
