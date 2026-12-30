using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Conecta la interfaz con la partida: los botones añaden comandos a la cola,
// y la interfaz se actualiza con los eventos. Va en el objeto HUD.
public class HUDController : MonoBehaviour
{
    private GameManager game;

    private Button btnForward, btnTurnLeft, btnTurnRight, btnWait, btnActivate;
    private Button btnRemoveLast, btnClear, btnExecute;
    private Transform levelText, objectivesText, counterText, executeLabel;
    private RectTransform programList;
    private GameObject itemTemplate;
    private readonly List<GameObject> items = new List<GameObject>();

    private int totalObjectives;
    private int activatedObjectives;
    private bool executing;

    [Header("Iconos del programa")]
    [SerializeField] private Sprite iconForward;
    [SerializeField] private Sprite iconTurnLeft;
    [SerializeField] private Sprite iconTurnRight;
    [SerializeField] private Sprite iconWait;
    [SerializeField] private Sprite iconActivate;

    private void Awake()
    {
        game = FindFirstObjectByType<GameManager>();

        // Buscamos los elementos por su nombre dentro del HUD
        btnForward = FindButton("BottomBar/CommandButtons/BtnForward");
        btnTurnLeft = FindButton("BottomBar/CommandButtons/BtnTurnLeft");
        btnTurnRight = FindButton("BottomBar/CommandButtons/BtnTurnRight");
        btnWait = FindButton("BottomBar/CommandButtons/BtnWait");
        btnActivate = FindButton("BottomBar/CommandButtons/BtnActivate");
        btnRemoveLast = FindButton("BottomBar/ControlButtons/BtnRemoveLast");
        btnClear = FindButton("BottomBar/ControlButtons/BtnClear");
        btnExecute = FindButton("BottomBar/ControlButtons/BtnExecute");

        levelText = transform.Find("TopBar/LevelText");
        objectivesText = transform.Find("TopBar/ObjectivesText");
        counterText = transform.Find("ProgramPanel/CounterText");
        executeLabel = btnExecute.transform.Find("Text");
        programList = (RectTransform)transform.Find("ProgramPanel/ProgramList");

        // El primer ejemplo de la lista sirve de plantilla; el resto se borran
        itemTemplate = programList.GetChild(0).gameObject;
        itemTemplate.SetActive(false);
        for (int i = programList.childCount - 1; i >= 1; i--)
            Destroy(programList.GetChild(i).gameObject);

        // Qué hace cada botón
        btnForward.onClick.AddListener(() => AddCommand(new MoveForwardCommand()));
        btnTurnLeft.onClick.AddListener(() => AddCommand(new TurnLeftCommand()));
        btnTurnRight.onClick.AddListener(() => AddCommand(new TurnRightCommand()));
        btnWait.onClick.AddListener(() => AddCommand(new WaitCommand()));
        btnActivate.onClick.AddListener(() => AddCommand(new ActivateCommand()));
        btnRemoveLast.onClick.AddListener(() => { game.Context.Queue.RemoveLast(); RefreshProgram(); });
        btnClear.onClick.AddListener(() => { game.Context.Queue.Clear(); RefreshProgram(); });
        btnExecute.onClick.AddListener(OnExecutePressed);
    }

    private void OnEnable()
    {
        GameEvents.OnLevelLoaded += HandleLevelLoaded;
        GameEvents.OnStateChanged += HandleStateChanged;
        GameEvents.OnObjectiveActivated += HandleObjectiveActivated;
        GameEvents.OnTick += HandleTick;
        GameEvents.OnLevelWon += HandleWon;
        GameEvents.OnLevelLost += HandleLost;
        GameEvents.OnRobotCaptured += HandleCaptured;
    }

    private void OnDisable()
    {
        GameEvents.OnLevelLoaded -= HandleLevelLoaded;
        GameEvents.OnStateChanged -= HandleStateChanged;
        GameEvents.OnObjectiveActivated -= HandleObjectiveActivated;
        GameEvents.OnTick -= HandleTick;
        GameEvents.OnLevelWon -= HandleWon;
        GameEvents.OnLevelLost -= HandleLost;
        GameEvents.OnRobotCaptured -= HandleCaptured;
    }

    // ---------- Botones ----------

    private void AddCommand(ICommand command)
    {
        game.Context.Queue.Add(command);   // si está lleno, no añade nada
        RefreshProgram();
    }

    private void OnExecutePressed()
    {
        IGameState state = game.StateMachine.Current;
        if (state is VictoryState || state is DefeatState) game.Retry();
        else game.ExecutePlan();
    }

    // ---------- Eventos ----------

    private void HandleLevelLoaded(SimulationContext ctx)
    {
        totalObjectives = ctx.Board.TotalObjectives();
        activatedObjectives = 0;
        SetText(levelText, game.LevelName);
        UpdateObjectives();
        RefreshProgram();
    }

    private void HandleStateChanged(IGameState state)
    {
        bool planning = state is PlanningState;
        bool finished = state is VictoryState || state is DefeatState;
        executing = state is ExecutingState;

        // Solo se puede editar el programa en la planificación
        btnForward.interactable = planning;
        btnTurnLeft.interactable = planning;
        btnTurnRight.interactable = planning;
        btnWait.interactable = planning;
        btnActivate.interactable = planning;
        btnRemoveLast.interactable = planning;
        btnClear.interactable = planning;
        btnExecute.interactable = planning || finished;

        SetText(executeLabel, finished ? "Reintentar" : "Ejecutar");
        if (planning) SetText(levelText, game.LevelName);
        RefreshProgram();
    }

    private void HandleObjectiveActivated(Vector2Int cell)
    {
        activatedObjectives++;
        UpdateObjectives();
    }

    private void HandleTick(int tick)
    {
        RefreshProgram();   // para resaltar la instrucción que se está ejecutando
    }

    private void HandleWon(int ticks) => SetText(levelText, "¡Has escapado! Turnos: " + ticks);
    private void HandleLost(string reason) => SetText(levelText, reason);
    private void HandleCaptured() => SetText(levelText, "¡Te han atrapado!");

    // ---------- Dibujar ----------

    private void UpdateObjectives()
    {
        SetText(objectivesText, "Objetivos " + activatedObjectives + "/" + totalObjectives);
    }

    // Vuelve a dibujar el programa: una casilla con icono por instrucción
    private void RefreshProgram()
    {
        foreach (GameObject item in items) Destroy(item);
        items.Clear();

        CommandQueue queue = game.Context.Queue;

        for (int i = 0; i < queue.Count; i++)
        {
            GameObject item = Instantiate(itemTemplate, programList);
            item.SetActive(true);
            item.transform.Find("Icon").GetComponent<Image>().sprite = IconFor(queue.Commands[i]);

            // La instrucción que se acaba de ejecutar sale resaltada
            if (executing && i == queue.CurrentIndex - 1)
                item.GetComponent<Image>().color = new Color(0f, 0.55f, 0.75f);

            items.Add(item);
        }

        SetText(counterText, queue.Count + " / " + queue.MaxInstructions);
    }

    // Elige el icono según el tipo de comando
    private Sprite IconFor(ICommand command)
    {
        if (command is MoveForwardCommand) return iconForward;
        if (command is TurnLeftCommand) return iconTurnLeft;
        if (command is TurnRightCommand) return iconTurnRight;
        if (command is WaitCommand) return iconWait;
        return iconActivate;
    }

    // ---------- Ayudas ----------

    private Button FindButton(string path)
    {
        Transform t = transform.Find(path);
        if (t == null) { Debug.LogError("HUD: no encuentro " + path); return null; }
        return t.GetComponent<Button>();
    }

    // Funciona con texto normal de Unity o con TextMeshPro
    private static void SetText(Transform t, string text)
    {
        if (t == null) return;
        TMP_Text tmp = t.GetComponent<TMP_Text>();
        if (tmp != null) { tmp.text = text; return; }
        Text legacy = t.GetComponent<Text>();
        if (legacy != null) legacy.text = text;
    }
}