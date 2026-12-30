using UnityEngine;

// PROVISIONAL: esqueleto para que compile el motor.
// Pilar completa la percepción, la máquina de estados y las estrategias.
public class DroneModel
{
    public Vector2Int Position { get; private set; }
    public Direction Facing { get; private set; }

    public DroneModel(Vector2Int start, Direction facing)
    {
        Position = start;
        Facing = facing;
    }

    // Devuelve si ve al robot (TODO Pilar)
    public bool Perceive(SimulationContext ctx)
    {
        return false;
    }

    // Decide el movimiento de este turno (TODO Pilar)
    public GridAction Act(SimulationContext ctx)
    {
        return GridAction.Stay;
    }

    // El motor lo llama si la casilla destino es transitable
    public void MoveTo(Vector2Int position)
    {
        Vector2Int delta = position - Position;
        if (delta == Vector2Int.up) Facing = Direction.North;
        else if (delta == Vector2Int.right) Facing = Direction.East;
        else if (delta == Vector2Int.down) Facing = Direction.South;
        else if (delta == Vector2Int.left) Facing = Direction.West;
        Position = position;
    }
}
