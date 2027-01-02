using System.Collections.Generic;
using UnityEngine;

// Un dron: dónde está, qué ve y qué decide. No sabe nada de cómo se dibuja.
// En cada turno el motor llama a Perceive (mirar) y luego a Act (decidir).
public class DroneModel
{
    private readonly DroneStateMachine stateMachine;
    private readonly int visionRange;   // casillas que ve hacia delante
    private readonly bool visionCone;   // true = cono de 90 grados, false = línea recta
    private int turn;

    public DroneType Type { get; }
    public IReadOnlyList<Vector2Int> Route { get; }
    public bool Loop { get; }
    public int TurnsPerMove { get; }    // cada cuántos turnos se mueve

    public Vector2Int Position { get; private set; }
    public Direction Facing { get; private set; }
    public bool SeesRobot { get; private set; }
    public Vector2Int LastSeen { get; private set; }   // última casilla donde vio al robot
    public EnemyState State => stateMachine.State;

    // El dron empieza en el primer punto de la ruta. Si loop es false, la recorre de ida y vuelta.
    public DroneModel(DroneType type, IReadOnlyList<Vector2Int> route, Direction facing, bool loop = false)
    {
        Type = type;
        Route = route;
        Loop = loop;
        Position = route[0];
        LastSeen = Position;
        Facing = facing;

        // Lo que distingue a cada tipo de dron
        visionRange = type == DroneType.Patroller ? 2 : 3;
        visionCone = type != DroneType.Patroller;
        TurnsPerMove = type == DroneType.Predictor ? 2 : 1;

        stateMachine = new DroneStateMachine(type, new PatrolStrategy(route, loop));
    }

    // ---------- Percepción ----------

    // Mira si ve al robot. Solo si lo ve apunta dónde está: así no hace trampas.
    public bool Perceive(SimulationContext ctx)
    {
        SeesRobot = CanSee(ctx.Board, ctx.Robot.Position);
        if (SeesRobot) LastSeen = ctx.Robot.Position;
        return SeesRobot;
    }

    // ¿Está la casilla en su zona de visión, sin paredes en medio?
    public bool CanSee(BoardModel board, Vector2Int cell)
    {
        Vector2Int offset = cell - Position;
        Vector2Int front = Facing.ToVector();
        Vector2Int right = Facing.TurnRight().ToVector();

        // Separamos la distancia en "hacia delante" y "hacia los lados"
        int forward = offset.x * front.x + offset.y * front.y;
        int side = Mathf.Abs(offset.x * right.x + offset.y * right.y);

        if (forward < 1 || forward > visionRange) return false;
        int maxSide = visionCone ? forward : 0;   // el cono se abre una casilla por paso
        if (side > maxSide) return false;

        return board.IsWalkable(cell) && board.HasLineOfSight(Position, cell);
    }

    // Todas las casillas que ve ahora (para dibujarlas)
    public List<Vector2Int> VisibleCells(BoardModel board)
    {
        List<Vector2Int> cells = new List<Vector2Int>();
        for (int x = 0; x < board.Width; x++)
            for (int y = 0; y < board.Height; y++)
            {
                Vector2Int cell = new Vector2Int(x, y);
                if (CanSee(board, cell)) cells.Add(cell);
            }
        return cells;
    }

    // Solo el patrullero atrapa con la vista: si lo ha visto antes de moverse
    // o si lo tiene en su zona después de moverse.
    public bool CapturesBySight(SimulationContext ctx)
    {
        if (Type != DroneType.Patroller) return false;
        return SeesRobot || CanSee(ctx.Board, ctx.Robot.Position);
    }

    // ---------- Decisión y movimiento ----------

    // Actualiza el estado y le pide el movimiento a la estrategia de ese estado
    public GridAction Act(SimulationContext ctx)
    {
        if (stateMachine.Update(this))
        {
            GameEvents.OnDroneStateChanged?.Invoke(this);
            if (State == EnemyState.Chase) GameEvents.OnRobotSpotted?.Invoke(this);   // empieza a perseguirlo
        }

        turn++;
        if (turn % TurnsPerMove != 0) return GridAction.Stay;   // el predictor descansa un turno
        return stateMachine.CurrentStrategy.Decide(this, ctx);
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
