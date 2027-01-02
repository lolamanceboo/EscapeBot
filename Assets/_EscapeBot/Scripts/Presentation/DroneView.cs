using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Dibuja y anima un dron: su movimiento, su ruta y las casillas que ve.
// Escucha los eventos de la simulación y no decide nada del juego.
// DroneSpawner lo añade a cada dron que crea.
public class DroneView : MonoBehaviour
{
    private const float MoveTime = 0.3f;       // menos que la duración de un turno
    private const float FlyHeight = 0.6f;
    private const float RouteHeight = 0.11f;   // el suelo acaba en 0.1
    private const float VisionHeight = 0.12f;

    private DroneModel drone;
    private BoardModel board;
    private Transform overlay;                 // aquí van la ruta y la visión, fuera del dron
    private Material visionMaterial;
    private Material routeMaterial;
    private Material lensMaterial;
    private Vector3 basePosition;              // posición sin contar el balanceo
    private readonly List<GameObject> visionTiles = new List<GameObject>();

    public void Init(DroneModel drone, BoardModel board, Transform overlay)
    {
        this.drone = drone;
        this.board = board;
        this.overlay = overlay;

        // Sprites/Default admite transparencia y Unity lo incluye siempre en la build
        Shader shader = Shader.Find("Sprites/Default");
        visionMaterial = new Material(shader);
        routeMaterial = new Material(shader) { color = new Color(1f, 1f, 1f, 0.45f) };
        lensMaterial = transform.Find("Lens").GetComponent<Renderer>().material;

        basePosition = ToWorld(drone.Position, FlyHeight);
        transform.position = basePosition;
        transform.rotation = Quaternion.Euler(0f, drone.Facing.ToAngle(), 0f);

        DrawRoute();
        DrawVision();
        ApplyColor();
    }

    private void OnEnable()
    {
        GameEvents.OnDroneMoved += HandleMoved;
        GameEvents.OnDroneStateChanged += HandleStateChanged;
    }

    private void OnDisable()
    {
        GameEvents.OnDroneMoved -= HandleMoved;
        GameEvents.OnDroneStateChanged -= HandleStateChanged;
    }

    // Los materiales creados por código hay que destruirlos a mano
    private void OnDestroy()
    {
        Destroy(visionMaterial);
        Destroy(routeMaterial);
        Destroy(lensMaterial);
    }

    // Balanceo suave de estar flotando
    private void Update()
    {
        transform.position = basePosition + Vector3.up * (Mathf.Sin(Time.time * 2.5f) * 0.04f);
    }

    // ---------- Eventos ----------

    // El evento llega a todos los drones: cada uno solo hace caso al suyo
    private void HandleMoved(DroneModel moved)
    {
        if (moved != drone) return;
        StopAllCoroutines();
        StartCoroutine(Fly());
    }

    private void HandleStateChanged(DroneModel changed)
    {
        if (changed == drone) ApplyColor();
    }

    // ---------- Animación ----------

    // Vuela a su nueva casilla mientras gira hacia donde va
    private IEnumerator Fly()
    {
        Vector3 startPosition = basePosition;
        Quaternion startRotation = transform.rotation;
        Vector3 endPosition = ToWorld(drone.Position, FlyHeight);
        Quaternion endRotation = Quaternion.Euler(0f, drone.Facing.ToAngle(), 0f);

        for (float t = 0f; t < 1f; t += Time.deltaTime / MoveTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t);
            basePosition = Vector3.Lerp(startPosition, endPosition, k);
            transform.rotation = Quaternion.Slerp(startRotation, endRotation, k);
            yield return null;
        }
        basePosition = endPosition;
        transform.rotation = endRotation;
        DrawVision();
    }

    // ---------- Dibujar ----------

    // Pinta un cuadrado transparente en cada casilla que ve
    private void DrawVision()
    {
        foreach (GameObject tile in visionTiles) Destroy(tile);
        visionTiles.Clear();

        foreach (Vector2Int cell in drone.VisibleCells(board))
        {
            GameObject tile = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Destroy(tile.GetComponent<Collider>());
            tile.name = "Vision";
            tile.transform.SetParent(overlay);
            tile.transform.position = ToWorld(cell, VisionHeight);
            tile.transform.rotation = Quaternion.Euler(90f, 0f, 0f);   // tumbado en el suelo
            tile.transform.localScale = Vector3.one * 0.9f;
            tile.GetComponent<Renderer>().sharedMaterial = visionMaterial;
            visionTiles.Add(tile);
        }
    }

    // La ruta es una línea por las mismas casillas que recorre el dron
    private void DrawRoute()
    {
        List<Vector2Int> cells = new List<Vector2Int> { drone.Route[0] };
        int legs = drone.Loop ? drone.Route.Count : drone.Route.Count - 1;
        for (int i = 0; i < legs; i++)
        {
            Vector2Int from = drone.Route[i];
            Vector2Int to = drone.Route[(i + 1) % drone.Route.Count];
            List<Vector2Int> path = PathfindingService.FindPath(board, from, to);
            if (path != null) cells.AddRange(path);
        }

        GameObject lineObject = new GameObject("Route");
        lineObject.transform.SetParent(overlay);
        lineObject.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        LineRenderer line = lineObject.AddComponent<LineRenderer>();
        line.alignment = LineAlignment.TransformZ;   // plana sobre el suelo
        line.sharedMaterial = routeMaterial;
        line.widthMultiplier = 0.08f;
        line.positionCount = cells.Count;
        for (int i = 0; i < cells.Count; i++) line.SetPosition(i, ToWorld(cells[i], RouteHeight));
    }

    // El color de la luz y de la zona de visión indica el peligro
    private void ApplyColor()
    {
        Color color = ColorFor(drone);
        visionMaterial.color = new Color(color.r, color.g, color.b, 0.35f);
        lensMaterial.SetColor("_BaseColor", color);
        lensMaterial.SetColor("_EmissionColor", color * 6f);
    }

    private static Color ColorFor(DroneModel drone)
    {
        Color red = new Color(1f, 0.2f, 0.2f);
        if (drone.Type == DroneType.Patroller) return red;   // entrar en su zona es perder

        switch (drone.State)
        {
            case EnemyState.Chase:  return red;
            case EnemyState.Search: return new Color(1f, 0.55f, 0.1f);    // naranja
            case EnemyState.Return: return new Color(0.35f, 0.65f, 1f);   // azul
            default:                return new Color(1f, 0.9f, 0.25f);    // amarillo
        }
    }

    private static Vector3 ToWorld(Vector2Int cell, float height) => new Vector3(cell.x, height, cell.y);
}
