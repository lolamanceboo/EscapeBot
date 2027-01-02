using System.Collections.Generic;

// Patrón State: guarda el estado del dron, decide cuándo cambia y qué
// estrategia de movimiento toca en cada uno.
//
//   Patrulla ──lo ve──> Persecución ──lo pierde──> Búsqueda ──no está──> Vuelta ──> Patrulla
//   (desde Búsqueda y Vuelta, si lo ve otra vez, pasa a Persecución)
//
// El patrullero no persigue: se queda siempre en Patrulla.
public class DroneStateMachine
{
    private const int MaxSearchTurns = 6;

    private readonly bool canChase;
    private readonly PatrolStrategy patrol;
    private readonly Dictionary<EnemyState, IEnemyStrategy> strategies;
    private int searchTurns;

    public EnemyState State { get; private set; } = EnemyState.Patrol;
    public IEnemyStrategy CurrentStrategy => strategies[State];

    public DroneStateMachine(DroneType type, PatrolStrategy patrol)
    {
        this.patrol = patrol;
        canChase = type != DroneType.Patroller;

        // Una estrategia por estado
        ChaseStrategy goToLastSeen = new ChaseStrategy();
        strategies = new Dictionary<EnemyState, IEnemyStrategy>
        {
            [EnemyState.Patrol] = patrol,
            [EnemyState.Chase]  = goToLastSeen,
            [EnemyState.Search] = goToLastSeen,   // va donde lo vio por última vez
            [EnemyState.Return] = patrol,         // va al punto de la ruta en el que la dejó
        };
        if (type == DroneType.Predictor)
            strategies[EnemyState.Chase] = new PredictiveInterceptStrategy();
    }

    // Se llama una vez por turno, después de mirar. Devuelve si ha cambiado de estado.
    public bool Update(DroneModel drone)
    {
        EnemyState previous = State;
        State = NextState(drone);
        if (State == EnemyState.Search) searchTurns++;
        else searchTurns = 0;
        return State != previous;
    }

    private EnemyState NextState(DroneModel drone)
    {
        if (!canChase) return EnemyState.Patrol;
        if (drone.SeesRobot) return EnemyState.Chase;

        switch (State)
        {
            case EnemyState.Chase:
                return EnemyState.Search;

            case EnemyState.Search:
                bool arrived = drone.Position == drone.LastSeen;
                return arrived || searchTurns >= MaxSearchTurns ? EnemyState.Return : EnemyState.Search;

            case EnemyState.Return:
                return drone.Position == patrol.Target ? EnemyState.Patrol : EnemyState.Return;

            default:
                return EnemyState.Patrol;
        }
    }
}
