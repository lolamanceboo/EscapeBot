// Guarda el estado actual de la partida y gestiona los cambios
public class GameStateMachine
{
    public IGameState Current { get; private set; }

    public void ChangeState(IGameState next)
    {
        Current?.Exit();
        Current = next;
        Current.Enter();
        GameEvents.OnStateChanged?.Invoke(Current);
    }

    public void Tick()
    {
        Current?.Tick();
    }
}
