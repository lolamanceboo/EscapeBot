using UnityEngine;

// Dibuja el tablero a partir de un mapa de texto.
// Cada letra es una casilla:  # = pared   . = suelo   O = objetivo   E = salida
public class BoardView : MonoBehaviour
{
    // Huecos que aparecen en el Inspector para arrastrar los prefabs
    [SerializeField] private GameObject floorPrefab;
    [SerializeField] private GameObject wallPrefab;
    [SerializeField] private GameObject objectivePrefab;
    [SerializeField] private GameObject exitPrefab;

    // Nivel de prueba (6x6). La primera fila es la de arriba del tablero.
    private string[] layout =
    {
        "......",
        ".#..O.",
        ".#.##.",
        "..O...",
        "##..#.",
        "....#E",
    };

    // Start se ejecuta solo al darle a Play
    private void Start()
    {
        Build();
    }

    public void Build()
    {
        int height = layout.Length;

        for (int y = 0; y < height; y++)
        {
            string row = layout[y];
            for (int x = 0; x < row.Length; x++)
            {
                GameObject prefab = PrefabFor(row[x]);
                if (prefab == null) continue;

                // Cada casilla mide 1x1, así que la casilla (x, y) va en la posición (x, 0, z)
                Vector3 pos = new Vector3(x, 0f, height - 1 - y);

                // Las paredes son más altas: las subimos para que no se hundan en el suelo
                if (prefab == wallPrefab) pos.y = -0.1f + wallPrefab.transform.localScale.y / 2f;

                // Crea una copia del prefab como hija de este objeto
                Instantiate(prefab, pos, Quaternion.identity, transform);
            }
        }
    }

    // Traduce cada letra del mapa a su prefab
    private GameObject PrefabFor(char c)
    {
        switch (c)
        {
            case '#': return wallPrefab;
            case '.': return floorPrefab;
            case 'O': return objectivePrefab;
            case 'E': return exitPrefab;
            default: return null;
        }
    }
}