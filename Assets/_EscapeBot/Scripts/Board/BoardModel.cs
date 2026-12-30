using UnityEngine;

// El tablero: una cuadrícula de casillas. (0,0) es la esquina de abajo a la izquierda.
public class BoardModel
{
    private readonly CellModel[,] cells;

    public int Width { get; }
    public int Height { get; }
    public Vector2Int ExitPosition { get; private set; }

    public BoardModel(CellType[,] types)
    {
        Width = types.GetLength(0);
        Height = types.GetLength(1);
        cells = new CellModel[Width, Height];

        for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
            {
                cells[x, y] = new CellModel(types[x, y]);
                if (types[x, y] == CellType.Exit) ExitPosition = new Vector2Int(x, y);
            }
    }

    public bool IsInside(Vector2Int p) => p.x >= 0 && p.y >= 0 && p.x < Width && p.y < Height;

    public CellModel GetCell(Vector2Int p) => IsInside(p) ? cells[p.x, p.y] : null;

    public bool IsWalkable(Vector2Int p) => IsInside(p) && cells[p.x, p.y].IsWalkable;

    public int PendingObjectives()
    {
        int count = 0;
        foreach (CellModel c in cells)
            if (c.Type == CellType.Objective && !c.Activated) count++;
        return count;
    }

    public int TotalObjectives()
    {
        int count = 0;
        foreach (CellModel c in cells)
            if (c.Type == CellType.Objective) count++;
        return count;
    }

    // Los láseres pasan 2 turnos apagados y 2 encendidos (encendidos en los turnos 2-3, 6-7, 10-11...)
    public static bool IsLaserOn(int tick) => tick % 4 >= 2;

    // ¿Hay una pared entre a y b? Recorre la línea recta entre las dos casillas
    // (algoritmo de Bresenham) y mira las casillas intermedias.
    public bool HasLineOfSight(Vector2Int a, Vector2Int b)
    {
        int x = a.x, y = a.y;
        int dx = Mathf.Abs(b.x - a.x), dy = -Mathf.Abs(b.y - a.y);
        int sx = a.x < b.x ? 1 : -1, sy = a.y < b.y ? 1 : -1;
        int err = dx + dy;

        while (true)
        {
            Vector2Int p = new Vector2Int(x, y);
            if (p != a && p != b)
            {
                CellModel c = GetCell(p);
                if (c == null || c.Type == CellType.Wall) return false;
            }
            if (p == b) return true;

            int e2 = 2 * err;
            if (e2 >= dy) { err += dy; x += sx; }
            if (e2 <= dx) { err += dx; y += sy; }
        }
    }

    // Crea un tablero a partir de un mapa de texto (la primera fila es la de arriba).
    // # pared   . suelo   O objetivo   E salida   L láser   R inicio del robot
    public static BoardModel FromLayout(string[] layout, out Vector2Int robotStart)
    {
        int height = layout.Length;
        int width = layout[0].Length;
        CellType[,] types = new CellType[width, height];
        robotStart = Vector2Int.zero;

        for (int row = 0; row < height; row++)
            for (int x = 0; x < width; x++)
            {
                int y = height - 1 - row;
                char c = layout[row][x];
                switch (c)
                {
                    case '#': types[x, y] = CellType.Wall; break;
                    case 'O': types[x, y] = CellType.Objective; break;
                    case 'E': types[x, y] = CellType.Exit; break;
                    case 'L': types[x, y] = CellType.Laser; break;
                    case 'R': types[x, y] = CellType.Floor; robotStart = new Vector2Int(x, y); break;
                    default: types[x, y] = CellType.Floor; break;
                }
            }

        return new BoardModel(types);
    }
}