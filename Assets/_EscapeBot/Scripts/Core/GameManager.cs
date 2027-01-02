using System.Collections.Generic;
using UnityEngine;

// Punto de entrada de la partida: crea el nivel y controla los estados.
public class GameManager : MonoBehaviour
{
    [SerializeField] private float stepDuration = 0.4f;   // segundos por turno
    [SerializeField] private string levelName = "Nivel 1 · Primer protocolo";
    [SerializeField] private int maxInstructions = 36;

    // Nivel de prueba hasta que estén los LevelDefinition (Pilar).
    // # pared   . suelo   O objetivo   E salida   L láser   R robot (empieza mirando al norte)
    private readonly string[] testLayout =
    {
        "##....##",
        "#..O#..#",
        "..#L..#.",
        ".##.##..",
        "...O...#",
        "#.#.##.O",
        "..#.....",
        "R.L.##.E",
    };

    public GameStateMachine StateMachine { get; private set; }
    public SimulationContext Context { get; private set; }
    public SimulationEngine Engine { get; private set; }
    public float StepDuration => stepDuration;
    public string LevelName => levelName;
    public int Retries { get; private set; }

    private void Start()
    {
        StateMachine = new GameStateMachine();
        StartLevel(0);
    }

    private void Update()
    {
        StateMachine?.Tick();
    }

    public void StartLevel(int index)
    {
        BuildLevel();
        StateMachine.ChangeState(new PlanningState(this));
    }

    // Crea todos los objetos de la partida (lo sustituirá LevelFactory)
    private void BuildLevel()
    {
        BoardModel board = BoardModel.FromLayout(testLayout, out Vector2Int start);
        RobotModel robot = new RobotModel(start, Direction.North);
        List<DroneModel> drones = new List<DroneModel>();
        CommandQueue queue = new CommandQueue(maxInstructions);

        Context = new SimulationContext(board, robot, drones, queue);
        Engine = new SimulationEngine(Context);
        GameEvents.OnLevelLoaded?.Invoke(Context);
    }

    public void ExecutePlan()
    {
        if (StateMachine.Current is PlanningState && Context.Queue.Count > 0)
            StateMachine.ChangeState(new ExecutingState(this));
    }

    // Reintentar = destruir y reconstruir el nivel desde sus datos
    public void Retry()
    {
        Retries++;
        StartLevel(0);
    }

    public void NextLevel()
    {
        StartLevel(0);   // cuando esté el LevelManager pasará al siguiente
    }

    public void BackToMenu()
    {
        StateMachine.ChangeState(new MenuState(this));
    }
}