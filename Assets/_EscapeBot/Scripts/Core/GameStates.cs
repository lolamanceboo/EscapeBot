using UnityEngine;

// Menú principal (la pantalla la hace Pilar)
public class MenuState : IGameState
{
    private readonly GameManager game;
    public MenuState(GameManager game) { this.game = game; }
    public void Enter() { }
    public void Exit() { }
    public void Tick() { }
}

// Planificación: el jugador monta el programa. Al entrar, la cola está vacía.
public class PlanningState : IGameState
{
    private readonly GameManager game;
    public PlanningState(GameManager game) { this.game = game; }
    public void Enter() { game.Context.Queue.Clear(); }
    public void Exit() { }
    public void Tick() { }
}

// Ejecución: cada stepDuration segundos se resuelve un turno
public class ExecutingState : IGameState
{
    private readonly GameManager game;
    private float timer;

    public ExecutingState(GameManager game) { this.game = game; }

    public void Enter()
    {
        game.Context.Queue.Restart();
        timer = 0f;
    }

    public void Exit() { }

    public void Tick()
    {
        timer += Time.deltaTime;
        if (timer < game.StepDuration) return;   // esperamos a que termine la animación
        timer = 0f;

        TickResult result = game.Engine.Step();
        if (result == TickResult.Victory) game.StateMachine.ChangeState(new VictoryState(game));
        else if (result == TickResult.Defeat) game.StateMachine.ChangeState(new DefeatState(game));
    }
}

// Victoria (puntuación y pantalla de resultados: Pilar)
public class VictoryState : IGameState
{
    private readonly GameManager game;
    public VictoryState(GameManager game) { this.game = game; }
    public void Enter() { }
    public void Exit() { }
    public void Tick() { }
}

// Derrota (pantalla de resultados: Pilar)
public class DefeatState : IGameState
{
    private readonly GameManager game;
    public DefeatState(GameManager game) { this.game = game; }
    public void Enter() { }
    public void Exit() { }
    public void Tick() { }
}
