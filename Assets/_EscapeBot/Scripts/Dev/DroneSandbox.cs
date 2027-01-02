using UnityEngine;

// SOLO PARA PROBAR: añade un dron al nivel de prueba mientras no exista LevelFactory.
// Va en la copia de la escena (GamePilar), nunca en Game. Se borrará con los niveles.
[DefaultExecutionOrder(-100)]   // se suscribe antes que DroneSpawner, para que el dron ya exista al dibujar
public class DroneSandbox : MonoBehaviour
{
    [SerializeField] private DroneType type = DroneType.Patroller;
    [SerializeField] private Vector2Int[] route = { new Vector2Int(5, 2), new Vector2Int(0, 2) };
    [SerializeField] private Direction facing = Direction.West;
    [SerializeField] private bool loop = false;

    private void OnEnable() => GameEvents.OnLevelLoaded += AddDrone;
    private void OnDisable() => GameEvents.OnLevelLoaded -= AddDrone;

    private void AddDrone(SimulationContext ctx)
    {
        ctx.Drones.Add(new DroneModel(type, route, facing, loop));
    }
}
