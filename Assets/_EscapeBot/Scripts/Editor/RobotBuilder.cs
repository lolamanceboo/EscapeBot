using UnityEditor;
using UnityEngine;

// HERRAMIENTA DE EDITOR (se puede borrar después de usarla).
// Rehace el prefab del robot con más piezas y lo pone en la escena.
// Menú: EscapeBot > Crear robot
public static class RobotBuilder
{
    const string MatFolder = "Assets/_EscapeBot/Materials";
    const string PrefabPath = "Assets/_EscapeBot/Prefabs/Robot.prefab";

    [MenuItem("EscapeBot/Crear robot")]
    public static void CreateRobot()
    {
        Material body = Load("M_RobotBody");
        Material face = Load("M_RobotFace");
        Material eye  = Load("M_RobotEye");
        Material dark = Load("M_RobotDark");
        if (body == null || face == null || eye == null || dark == null) return;

        // Raíz: la mueve RobotView de casilla en casilla
        GameObject root = new GameObject("Robot");
        root.AddComponent<RobotView>();

        // Model: lo que se anima (rebote, inclinación...)
        Transform model = new GameObject("Model").transform;
        model.SetParent(root.transform, false);

        Part(model, "FootL",      PrimitiveType.Cube,     new Vector3(-0.13f, 0.05f, 0f),    new Vector3(0.15f, 0.1f, 0.3f),    dark);
        Part(model, "FootR",      PrimitiveType.Cube,     new Vector3(0.13f, 0.05f, 0f),     new Vector3(0.15f, 0.1f, 0.3f),    dark);
        Part(model, "Body",       PrimitiveType.Cube,     new Vector3(0f, 0.3f, 0f),         new Vector3(0.46f, 0.4f, 0.36f),   body);
        Part(model, "ChestLight", PrimitiveType.Cube,     new Vector3(0f, 0.33f, 0.185f),    new Vector3(0.12f, 0.06f, 0.02f),  eye);
        Part(model, "Neck",       PrimitiveType.Cylinder, new Vector3(0f, 0.54f, 0f),        new Vector3(0.12f, 0.04f, 0.12f),  dark);

        // La cabeza va dentro de su propio objeto para poder girarla o inclinarla
        Transform head = new GameObject("HeadPivot").transform;
        head.SetParent(model, false);
        head.localPosition = new Vector3(0f, 0.58f, 0f);
        Part(head, "Head",       PrimitiveType.Cube,     new Vector3(0f, 0.18f, 0f),    new Vector3(0.56f, 0.36f, 0.46f),  body);
        Part(head, "Face",       PrimitiveType.Cube,     new Vector3(0f, 0.18f, 0.226f), new Vector3(0.46f, 0.26f, 0.02f), face);
        Part(head, "EyeL",       PrimitiveType.Sphere,   new Vector3(-0.1f, 0.2f, 0.24f), new Vector3(0.09f, 0.09f, 0.02f), eye);
        Part(head, "EyeR",       PrimitiveType.Sphere,   new Vector3(0.1f, 0.2f, 0.24f),  new Vector3(0.09f, 0.09f, 0.02f), eye);
        Part(head, "Antenna",    PrimitiveType.Cylinder, new Vector3(0f, 0.42f, 0f),     new Vector3(0.025f, 0.06f, 0.025f), dark);
        Part(head, "AntennaTip", PrimitiveType.Sphere,   new Vector3(0f, 0.52f, 0f),     new Vector3(0.08f, 0.08f, 0.08f),  eye);

        // Brazos: cada uno cuelga de un "hombro" que es lo que gira al andar
        Arm(model, "ShoulderL", -0.27f, body, dark);
        Arm(model, "ShoulderR",  0.27f, body, dark);

        // Guarda el prefab (sustituye al anterior) y lo pone en la escena
        PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        Object.DestroyImmediate(root);

        GameObject old = GameObject.Find("Robot");
        if (old != null) Undo.DestroyObjectImmediate(old);

        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        instance.transform.position = new Vector3(0f, 0.1f, 0f);
        instance.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        Undo.RegisterCreatedObjectUndo(instance, "Crear robot");
        Selection.activeGameObject = instance;
    }

    static void Arm(Transform parent, string name, float x, Material body, Material dark)
    {
        Transform shoulder = new GameObject(name).transform;
        shoulder.SetParent(parent, false);
        shoulder.localPosition = new Vector3(x, 0.46f, 0f);
        Part(shoulder, "Arm",  PrimitiveType.Cube,   new Vector3(0f, -0.13f, 0f), new Vector3(0.08f, 0.26f, 0.1f), dark);
        Part(shoulder, "Hand", PrimitiveType.Sphere, new Vector3(0f, -0.28f, 0f), new Vector3(0.1f, 0.1f, 0.1f),  body);
    }

    static void Part(Transform parent, string name, PrimitiveType shape, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject p = GameObject.CreatePrimitive(shape);
        p.name = name;
        p.transform.SetParent(parent, false);
        p.transform.localPosition = pos;
        p.transform.localScale = scale;
        p.GetComponent<Renderer>().sharedMaterial = mat;
        Object.DestroyImmediate(p.GetComponent<Collider>());
    }

    static Material Load(string name)
    {
        Material m = AssetDatabase.LoadAssetAtPath<Material>(MatFolder + "/" + name + ".mat");
        if (m == null) Debug.LogError("No encuentro el material " + name);
        return m;
    }
}
