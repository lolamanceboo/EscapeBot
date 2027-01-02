using UnityEngine;

// Al cargar un nivel, crea un dron en pantalla por cada DroneModel de la partida.
// Al reintentar, borra los anteriores y los vuelve a crear.
public class DroneSpawner : MonoBehaviour
{
    [SerializeField] private GameObject dronePrefab;

    private void OnEnable() => GameEvents.OnLevelLoaded += Build;
    private void OnDisable() => GameEvents.OnLevelLoaded -= Build;

    private void Build(SimulationContext ctx)
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
            Destroy(transform.GetChild(i).gameObject);

        foreach (DroneModel drone in ctx.Drones)
        {
            // Un grupo por dron: el propio dron, su ruta y su visión
            Transform group = new GameObject("Drone " + drone.Type).transform;
            group.SetParent(transform);

            GameObject body = Instantiate(dronePrefab, group);
            body.AddComponent<DroneView>().Init(drone, ctx.Board, group);
        }
    }
}
