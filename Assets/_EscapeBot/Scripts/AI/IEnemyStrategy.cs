// Patrón Strategy: cada forma de decidir el movimiento es una clase distinta.
// El dron no sabe cuál está usando, solo le pide la siguiente acción.
public interface IEnemyStrategy
{
    GridAction Decide(DroneModel drone, SimulationContext ctx);
}
