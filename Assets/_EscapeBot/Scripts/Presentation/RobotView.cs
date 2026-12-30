using System.Collections;
using UnityEngine;

// Dibuja y anima el robot. Escucha los eventos de la simulación:
// no decide nada del juego, solo enseña lo que ha pasado.
// Va en la raíz del prefab Robot (que tiene dentro "Model").
public class RobotView : MonoBehaviour
{
    [SerializeField] private float moveTime = 0.3f;   // menos que la duración de un turno
    private const float Height = 0.1f;                // altura sobre el suelo

    // Piezas que animamos (se buscan por nombre)
    private Transform model, head, shoulderL, shoulderR, antennaTip;
    private Renderer[] lights;                        // ojos, luz del pecho y antena
    private Color lightColor;

    private bool posing;                              // true durante victoria o derrota (sin respirar)

    private void Awake()
    {
        model      = transform.Find("Model");
        head       = model.Find("HeadPivot");
        shoulderL  = model.Find("ShoulderL");
        shoulderR  = model.Find("ShoulderR");
        antennaTip = head.Find("AntennaTip");
        lights = new[]
        {
            head.Find("EyeL").GetComponent<Renderer>(),
            head.Find("EyeR").GetComponent<Renderer>(),
            model.Find("ChestLight").GetComponent<Renderer>(),
            antennaTip.GetComponent<Renderer>(),
        };
        lightColor = lights[0].sharedMaterial.GetColor("_BaseColor");
    }

    private void OnEnable()
    {
        GameEvents.OnLevelLoaded += HandleLevelLoaded;
        GameEvents.OnRobotMoved += HandleMoved;
        GameEvents.OnRobotRotated += HandleRotated;
        GameEvents.OnRobotBlocked += HandleBlocked;
        GameEvents.OnObjectiveActivated += HandleActivated;
        GameEvents.OnLevelWon += HandleWon;
        GameEvents.OnRobotCaptured += HandleCaptured;
        GameEvents.OnLevelLost += HandleLost;
    }

    private void OnDisable()
    {
        GameEvents.OnLevelLoaded -= HandleLevelLoaded;
        GameEvents.OnRobotMoved -= HandleMoved;
        GameEvents.OnRobotRotated -= HandleRotated;
        GameEvents.OnRobotBlocked -= HandleBlocked;
        GameEvents.OnObjectiveActivated -= HandleActivated;
        GameEvents.OnLevelWon -= HandleWon;
        GameEvents.OnRobotCaptured -= HandleCaptured;
        GameEvents.OnLevelLost -= HandleLost;
    }

    // "Respirar": un rebote suave mientras no está haciendo otra cosa
    private void Update()
    {
        if (posing) return;
        model.localPosition = new Vector3(0f, Mathf.Sin(Time.time * 3f) * 0.015f, 0f);
    }

    // ---------- Eventos ----------

    private void HandleLevelLoaded(SimulationContext ctx)
    {
        StopAllCoroutines();
        posing = false;
        transform.position = ToWorld(ctx.Robot.Position);
        transform.rotation = Quaternion.Euler(0f, ctx.Robot.Facing.ToAngle(), 0f);
        model.localRotation = Quaternion.identity;
        head.localRotation = Quaternion.identity;
        shoulderL.localRotation = Quaternion.identity;
        shoulderR.localRotation = Quaternion.identity;
        SetLights(lightColor);
    }

    private void HandleMoved(Vector2Int cell) => StartCoroutine(Walk(ToWorld(cell)));
    private void HandleRotated(Direction d) => StartCoroutine(Turn(Quaternion.Euler(0f, d.ToAngle(), 0f)));
    private void HandleBlocked() => StartCoroutine(Bump());
    private void HandleActivated(Vector2Int cell) => StartCoroutine(Activate());
    private void HandleWon(int ticks) => StartCoroutine(Celebrate());
    private void HandleCaptured() => StartCoroutine(Caught());
    private void HandleLost(string reason) => StartCoroutine(Sad());

    // ---------- Animaciones ----------

    // Andar: se desliza a la casilla con un saltito y balancea los brazos
    private IEnumerator Walk(Vector3 target)
    {
        Vector3 start = transform.position;
        for (float t = 0f; t < 1f; t += Time.deltaTime / moveTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t);
            Vector3 p = Vector3.Lerp(start, target, k);
            p.y += Mathf.Sin(k * Mathf.PI) * 0.08f;
            transform.position = p;

            float swing = Mathf.Sin(t * Mathf.PI * 2f) * 35f;
            shoulderL.localRotation = Quaternion.Euler(swing, 0f, 0f);
            shoulderR.localRotation = Quaternion.Euler(-swing, 0f, 0f);
            yield return null;
        }
        transform.position = target;
        shoulderL.localRotation = Quaternion.identity;
        shoulderR.localRotation = Quaternion.identity;
    }

    // Girar: rota todo el robot; la cabeza se adelanta un poco
    private IEnumerator Turn(Quaternion target)
    {
        Quaternion start = transform.rotation;
        for (float t = 0f; t < 1f; t += Time.deltaTime / moveTime)
        {
            transform.rotation = Quaternion.Slerp(start, target, Mathf.SmoothStep(0f, 1f, t));
            head.localRotation = Quaternion.Euler(0f, Mathf.Sin(t * Mathf.PI) * 15f, 0f);
            yield return null;
        }
        transform.rotation = target;
        head.localRotation = Quaternion.identity;
    }

    // Chocar contra una pared: va un poco hacia delante y vuelve
    private IEnumerator Bump()
    {
        Vector3 start = transform.position;
        Vector3 forward = transform.forward * 0.15f;
        for (float t = 0f; t < 1f; t += Time.deltaTime / moveTime)
        {
            transform.position = start + forward * Mathf.Sin(t * Mathf.PI);
            yield return null;
        }
        transform.position = start;
    }

    // Activar: levanta los brazos y la antena da un destello
    private IEnumerator Activate()
    {
        for (float t = 0f; t < 1f; t += Time.deltaTime / moveTime)
        {
            float k = Mathf.Sin(t * Mathf.PI);
            shoulderL.localRotation = Quaternion.Euler(0f, 0f, -k * 70f);
            shoulderR.localRotation = Quaternion.Euler(0f, 0f, k * 70f);
            antennaTip.localScale = Vector3.one * (0.08f + k * 0.06f);
            yield return null;
        }
        shoulderL.localRotation = Quaternion.identity;
        shoulderR.localRotation = Quaternion.identity;
        antennaTip.localScale = Vector3.one * 0.08f;
    }

    // Victoria: dos saltos con giro y los brazos arriba
    private IEnumerator Celebrate()
    {
        yield return new WaitForSeconds(moveTime);   // que termine de llegar
        posing = true;
        Quaternion baseRot = transform.rotation;
        for (int jump = 0; jump < 2; jump++)
        {
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.5f)
            {
                model.localPosition = new Vector3(0f, Mathf.Sin(t * Mathf.PI) * 0.35f, 0f);
                transform.rotation = baseRot * Quaternion.Euler(0f, t * 360f, 0f);
                shoulderL.localRotation = Quaternion.Euler(0f, 0f, -150f);
                shoulderR.localRotation = Quaternion.Euler(0f, 0f, 150f);
                yield return null;
            }
        }
        transform.rotation = baseRot;
        model.localPosition = Vector3.zero;
    }

    // Capturado: las luces se ponen rojas y tiembla
    private IEnumerator Caught()
    {
        yield return new WaitForSeconds(moveTime);
        posing = true;
        SetLights(new Color(1f, 0.23f, 0.23f));
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.6f)
        {
            model.localPosition = new Vector3(Mathf.Sin(t * 60f) * 0.03f, 0f, 0f);
            yield return null;
        }
        model.localPosition = Vector3.zero;
        model.localRotation = Quaternion.Euler(0f, 0f, 12f);   // se queda ladeado
    }

    // Sin instrucciones: baja la cabeza y niega
    private IEnumerator Sad()
    {
        yield return new WaitForSeconds(moveTime);
        posing = true;
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.8f)
        {
            head.localRotation = Quaternion.Euler(20f, Mathf.Sin(t * Mathf.PI * 4f) * 20f, 0f);
            yield return null;
        }
        head.localRotation = Quaternion.Euler(20f, 0f, 0f);
    }

    // ---------- Ayudas ----------

    private void SetLights(Color c)
    {
        foreach (Renderer r in lights)
        {
            r.material.SetColor("_BaseColor", c);
            r.material.SetColor("_EmissionColor", c * 6f);
        }
    }

    private static Vector3 ToWorld(Vector2Int cell) => new Vector3(cell.x, Height, cell.y);
}
