using System;
using UnityEngine;

// Patrón Observer: la simulación publica lo que pasa y las vistas se suscriben.
// La simulación no sabe quién la está dibujando.
public static class GameEvents
{
    public static Action<SimulationContext> OnLevelLoaded;   // nivel construido
    public static Action<IGameState> OnStateChanged;         // cambio de estado de la partida
    public static Action<int> OnTick;                        // ha pasado un turno (número de turno)

    public static Action<Vector2Int> OnRobotMoved;           // el robot ha avanzado a esa casilla
    public static Action<Direction> OnRobotRotated;          // el robot ha girado
    public static Action OnRobotBlocked;                     // el robot ha chocado con una pared
    public static Action<Vector2Int> OnObjectiveActivated;   // se ha activado el objetivo de esa casilla

    public static Action<DroneModel> OnDroneMoved;           // un dron se ha movido
    public static Action<DroneModel> OnDroneStateChanged;    // un dron ha cambiado de estado (Pilar)

    public static Action<DroneModel> OnRobotSpotted;         // un dron ha visto al robot y empieza a perseguirlo (Pilar)
    public static Action OnRobotCaptured;                    // derrota por captura
    public static Action OnRobotFell;                        // derrota: se ha caído del tablero
    public static Action OnRobotBurned;                      // derrota: le ha dado un láser
    public static Action<int> OnLevelWon;                    // victoria (turnos usados)
    public static Action<string> OnLevelLost;                // derrota por otro motivo
}

