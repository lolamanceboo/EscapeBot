using UnityEngine;

// El robot: dónde está y hacia dónde mira
public class RobotModel
{
    public Vector2Int Position { get; private set; }
    public Direction Facing { get; private set; }

    public RobotModel(Vector2Int start, Direction facing)
    {
        Position = start;
        Facing = facing;
    }

    public void MoveTo(Vector2Int position)
    {
        Position = position;
    }

    public void Rotate(bool clockwise)
    {
        Facing = clockwise ? Facing.TurnRight() : Facing.TurnLeft();
    }
}
