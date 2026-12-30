using System.Collections.Generic;
using UnityEngine;

// Dibuja el tablero a partir del BoardModel cuando se carga un nivel.
// Al reintentar, destruye las casillas y las vuelve a crear.
public class BoardView : MonoBehaviour
{
    [SerializeField] private GameObject floorPrefab;
    [SerializeField] private GameObject wallPrefab;
    [SerializeField] private GameObject objectivePrefab;
    [SerializeField] private GameObject exitPrefab;
    [SerializeField] private GameObject laserPrefab;
    [SerializeField] private Color activatedColor = new Color(0.25f, 0.3f, 0.35f);

    // Casillas objetivo dibujadas, para cambiarles el color al activarlas
    private readonly Dictionary<Vector2Int, Renderer> objectives = new Dictionary<Vector2Int, Renderer>();

    // Rayos de los láseres, para encenderlos y apagarlos cada turno
    private readonly List<GameObject> beams = new List<GameObject>();

    private void OnEnable()
    {
        GameEvents.OnLevelLoaded += Build;
        GameEvents.OnObjectiveActivated += HandleObjectiveActivated;
        GameEvents.OnTick += ShowLasers;
    }

    private void OnDisable()
    {
        GameEvents.OnLevelLoaded -= Build;
        GameEvents.OnObjectiveActivated -= HandleObjectiveActivated;
        GameEvents.OnTick -= ShowLasers;
    }

    private void Build(SimulationContext ctx)
    {
        // Borra el tablero anterior
        for (int i = transform.childCount - 1; i >= 0; i--)
            Destroy(transform.GetChild(i).gameObject);
        objectives.Clear();
        beams.Clear();

        BoardModel board = ctx.Board;
        for (int x = 0; x < board.Width; x++)
            for (int y = 0; y < board.Height; y++)
            {
                Vector2Int cell = new Vector2Int(x, y);
                CellType type = board.GetCell(cell).Type;
                GameObject prefab = PrefabFor(type);

                // Cada casilla mide 1x1: la casilla (x, y) va en la posición (x, 0, y)
                Vector3 pos = new Vector3(x, 0f, y);
                if (type == CellType.Wall) pos.y = -0.1f + wallPrefab.transform.localScale.y / 2f;

                GameObject tile = Instantiate(prefab, pos, Quaternion.identity, transform);
                if (type == CellType.Objective) objectives[cell] = tile.GetComponent<Renderer>();
                if (type == CellType.Laser) beams.Add(tile.transform.Find("Beam").gameObject);
            }

        ShowLasers(0);   // al empezar (turno 0) los láseres están apagados
    }

    // El objetivo activado se apaga
    private void HandleObjectiveActivated(Vector2Int cell)
    {
        if (!objectives.TryGetValue(cell, out Renderer r)) return;
        r.material.color = activatedColor;
        r.material.DisableKeyword("_EMISSION");
    }

    // Enciende o apaga los rayos según el turno (la regla está en BoardModel)
    private void ShowLasers(int tick)
    {
        bool on = BoardModel.IsLaserOn(tick);
        foreach (GameObject beam in beams) beam.SetActive(on);
    }

    private GameObject PrefabFor(CellType type)
    {
        switch (type)
        {
            case CellType.Wall: return wallPrefab;
            case CellType.Objective: return objectivePrefab;
            case CellType.Exit: return exitPrefab;
            case CellType.Laser: return laserPrefab;
            default: return floorPrefab;
        }
    }
}