using UnityEngine;

// Las 4 direcciones del tablero. North = hacia +Z en el mundo (arriba del tablero).
public enum Direction { North, East, South, West }

public static class DirectionExtensions
{
    // Cuánto se mueve en la cuadrícula al avanzar en esa dirección
    public static Vector2Int ToVector(this Direction d)
    {
        switch (d)
        {
            case Direction.North: return new Vector2Int(0, 1);
            case Direction.East:  return new Vector2Int(1, 0);
            case Direction.South: return new Vector2Int(0, -1);
            default:              return new Vector2Int(-1, 0);
        }
    }

    // Girar 90 grados (el enum va en sentido horario: N, E, S, O)
    public static Direction TurnRight(this Direction d) => (Direction)(((int)d + 1) % 4);
    public static Direction TurnLeft(this Direction d)  => (Direction)(((int)d + 3) % 4);

    // Ángulo de rotación en Y para dibujarlo
    public static float ToAngle(this Direction d) => (int)d * 90f;
}
