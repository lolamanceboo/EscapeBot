using UnityEngine;

// Lo que decide hacer un dron en un turno: quedarse quieto o moverse una casilla
public enum GridAction { Stay, North, East, South, West }

public static class GridActionExtensions
{
    public static Vector2Int ToVector(this GridAction a)
    {
        switch (a)
        {
            case GridAction.North: return new Vector2Int(0, 1);
            case GridAction.East:  return new Vector2Int(1, 0);
            case GridAction.South: return new Vector2Int(0, -1);
            case GridAction.West:  return new Vector2Int(-1, 0);
            default:               return Vector2Int.zero;
        }
    }
}
