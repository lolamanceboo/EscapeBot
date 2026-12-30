// Una casilla del tablero
public class CellModel
{
    public CellType Type { get; }
    public bool Activated { get; private set; }

    public CellModel(CellType type)
    {
        Type = type;
    }

    public bool IsWalkable => Type != CellType.Wall;

    // Solo los objetivos se activan, y solo una vez
    public bool Activate()
    {
        if (Type != CellType.Objective || Activated) return false;
        Activated = true;
        return true;
    }
}
