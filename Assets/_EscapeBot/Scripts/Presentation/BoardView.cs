using System.Collections;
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
    [SerializeField] private Material exitClosedMaterial;   // la salida mientras quedan pilas

    [Header("Animación de entrada")]
    [SerializeField] private float dropHeight = 4f;    // desde qué altura caen las casillas
    [SerializeField] private float dropTime = 0.35f;   // lo que tarda en caer cada una
    [SerializeField] private float dropDelay = 0.04f;  // retraso entre casillas (efecto ola)

    private bool firstBuild = true;   // la animación de entrada solo sale la primera vez

    private BoardModel board;

    // Las pilas de cada casilla objetivo, para esconderlas al recogerlas
    private readonly Dictionary<Vector2Int, GameObject> batteries = new Dictionary<Vector2Int, GameObject>();

    // La salida: empieza cerrada y se abre al recoger todas las pilas
    private Renderer exitRenderer;
    private Material exitOpenMaterial;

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
        StopAllCoroutines();   // por si se reintenta mientras hay animaciones a medias
        bool animate = firstBuild;
        firstBuild = false;

        // Borra el tablero anterior
        for (int i = transform.childCount - 1; i >= 0; i--)
            Destroy(transform.GetChild(i).gameObject);
        batteries.Clear();
        beams.Clear();

        board = ctx.Board;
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
                if (type == CellType.Objective) batteries[cell] = tile.transform.Find("Battery").gameObject;
                if (type == CellType.Exit) exitRenderer = tile.GetComponent<Renderer>();
                if (type == CellType.Laser) beams.Add(tile.transform.Find("Beam").gameObject);

                // Las casillas caen en diagonal, empezando por la esquina (0, 0)
                if (animate) StartCoroutine(DropIn(tile.transform, pos, (x + y) * dropDelay));
            }

        ShowLasers(0);   // al empezar (turno 0) los láseres están apagados

        // La salida empieza cerrada (si el nivel tiene pilas)
        exitOpenMaterial = exitRenderer.sharedMaterial;
        if (board.PendingObjectives() > 0) exitRenderer.sharedMaterial = exitClosedMaterial;
    }

    // Al recoger una pila: desaparece con chispas. Si era la última, se abre la salida
    private void HandleObjectiveActivated(Vector2Int cell)
    {
        if (batteries.TryGetValue(cell, out GameObject battery))
        {
            battery.SetActive(false);
            ParticleSystem sparks = battery.transform.parent.GetComponentInChildren<ParticleSystem>();
            if (sparks != null) sparks.Play();
        }

        if (board.PendingObjectives() == 0)
        {
            exitRenderer.sharedMaterial = exitOpenMaterial;
            StartCoroutine(Pulse(exitRenderer.transform));
        }
    }

    // Enciende o apaga los rayos según el turno (la regla está en BoardModel)
    private void ShowLasers(int tick)
    {
        bool on = BoardModel.IsLaserOn(tick);
        foreach (GameObject beam in beams)
            if (beam != null) beam.SetActive(on);
    }

    // ---------- Animaciones (corrutinas) ----------

    // Una casilla cae desde arriba hasta su sitio
    private IEnumerator DropIn(Transform tile, Vector3 target, float delay)
    {
        Vector3 start = target + Vector3.up * dropHeight;
        tile.position = start;
        yield return new WaitForSeconds(delay);

        float t = 0f;
        while (t < 1f)
        {
            if (tile == null) yield break;   // la casilla se ha borrado (reintento)
            t += Time.deltaTime / dropTime;
            float k = 1f - (1f - t) * (1f - t);   // empieza rápido y frena al llegar
            tile.position = Vector3.Lerp(start, target, k);
            yield return null;   // espera al siguiente frame
        }
        tile.position = target;
    }

    // La salida se hincha un momento al abrirse
    private IEnumerator Pulse(Transform exit)
    {
        Vector3 baseScale = exit.localScale;
        float duration = 0.4f;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float s = 1f + 0.25f * Mathf.Sin(time / duration * Mathf.PI);   // 1 → 1.25 → 1
            exit.localScale = new Vector3(baseScale.x * s, baseScale.y, baseScale.z * s);
            yield return null;
        }
        exit.localScale = baseScale;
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