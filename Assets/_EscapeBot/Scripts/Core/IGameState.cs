// Patrón State: cada estado de la partida es una clase con su comportamiento
public interface IGameState
{
    void Enter();   // al entrar en el estado
    void Exit();    // al salir
    void Tick();    // cada frame mientras se está en el estado
}
