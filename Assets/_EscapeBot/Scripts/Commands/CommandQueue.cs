using System.Collections.Generic;
using UnityEngine;

// El programa del jugador: una lista de comandos con un máximo por nivel.
// Durante la ejecución, un cursor indica cuál toca.
public class CommandQueue
{
    private readonly List<ICommand> commands = new List<ICommand>();
    private int cursor;

    public int MaxInstructions { get; }
    public int Count => commands.Count;
    public int CurrentIndex => cursor;
    public bool IsFinished => cursor >= commands.Count;
    public IReadOnlyList<ICommand> Commands => commands;

    public CommandQueue(int maxInstructions)
    {
        MaxInstructions = maxInstructions;
    }

    // Devuelve false si ya se ha llegado al máximo
    public bool Add(ICommand command)
    {
        if (commands.Count >= MaxInstructions) return false;
        commands.Add(command);
        return true;
    }

    public void RemoveLast()
    {
        if (commands.Count > 0) commands.RemoveAt(commands.Count - 1);
    }

    public void Clear()
    {
        commands.Clear();
        cursor = 0;
    }

    // Vuelve al principio para ejecutar
    public void Restart()
    {
        cursor = 0;
    }

    // Siguiente comando a ejecutar (null si ya no quedan)
    public ICommand Next()
    {
        if (IsFinished) return null;
        return commands[cursor++];
    }

    // Las k siguientes instrucciones sin ejecutarlas (para el Predictor)
    public ICommand[] Peek(int k)
    {
        int n = Mathf.Clamp(commands.Count - cursor, 0, k);
        ICommand[] result = new ICommand[n];
        for (int i = 0; i < n; i++) result[i] = commands[cursor + i];
        return result;
    }
}
