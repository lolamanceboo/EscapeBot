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

    // Efectos de partículas (hijos del prefab, se buscan por nombre)
    private ParticleSystem confetti;                  // confeti al ganar
    private ParticleSystem smoke;                     // humo cuando le da el láser
    private ParticleSystem puff;                      // nube al desaparecer (dron)
    private GameObject stars;                         // estrellitas de mareo al chocar
    private Transform scanRing;                       // anillo del escáner del dron
    private Transform eyeL, eyeR;                     // los ojos (se agrandan del susto)

    // Para poder dejar el robot como nuevo al reintentar
    private Renderer[] parts;                         // todas las piezas del robot
    private Material[] originalMaterials;             // el material original de cada pieza
    private Vector3 headStartPosition;
    private Vector3 eyeScale;

    private void Awake()
    {
        model = transform.Find("Model");
        head = model.Find("HeadPivot");
        shoulderL = model.Find("ShoulderL");
        shoulderR = model.Find("ShoulderR");
        antennaTip = head.Find("AntennaTip");
        lights = new[]
        {
            head.Find("EyeL").GetComponent<Renderer>(),
            head.Find("EyeR").GetComponent<Renderer>(),
            model.Find("ChestLight").GetComponent<Renderer>(),
            antennaTip.GetComponent<Renderer>(),
        };
        lightColor = lights[0].sharedMaterial.GetColor("_BaseColor");

        confetti = transform.Find("Confetti").GetComponent<ParticleSystem>();
        smoke = transform.Find("Smoke").GetComponent<ParticleSystem>();
        puff = transform.Find("Puff").GetComponent<ParticleSystem>();
        scanRing = transform.Find("ScanRing");
        stars = head.Find("Stars").gameObject;
        eyeL = head.Find("EyeL");
        eyeR = head.Find("EyeR");

        parts = model.GetComponentsInChildren<Renderer>(true);
        originalMaterials = new Material[parts.Length];
        for (int i = 0; i < parts.Length; i++) originalMaterials[i] = parts[i].sharedMaterial;

        headStartPosition = head.localPosition;
        eyeScale = eyeL.localScale;
        stars.SetActive(false);
        scanRing.gameObject.SetActive(false);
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
        GameEvents.OnRobotSpotted += HandleSpotted;
        GameEvents.OnRobotFell += HandleFell;
        GameEvents.OnRobotBurned += HandleBurned;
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
        GameEvents.OnRobotSpotted -= HandleSpotted;
        GameEvents.OnRobotFell -= HandleFell;
        GameEvents.OnRobotBurned -= HandleBurned;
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
        // Deja el robot como nuevo (por si se quemó, desapareció o se cayó)
        model.gameObject.SetActive(true);
        for (int i = 0; i < parts.Length; i++) parts[i].sharedMaterial = originalMaterials[i];
        head.localPosition = headStartPosition;
        eyeL.localScale = eyeScale;
        eyeR.localScale = eyeScale;
        stars.SetActive(false);
        scanRing.gameObject.SetActive(false);
        SetLights(lightColor);
    }

    private void HandleMoved(Vector2Int cell) => StartCoroutine(Walk(ToWorld(cell)));
    private void HandleRotated(Direction d) => StartCoroutine(Turn(Quaternion.Euler(0f, d.ToAngle(), 0f)));
    private void HandleBlocked() => StartCoroutine(Bump());
    private void HandleActivated(Vector2Int cell) => StartCoroutine(Activate());
    private void HandleWon(int ticks)
    {
        StartCoroutine(Celebrate());
        confetti.Play();
    }

    private void HandleSpotted(DroneModel drone) => StartCoroutine(Scared());

    // En las derrotas ponemos posing = true YA, antes de que llegue OnLevelLost,
    // para que no se ponga también la animación de "sin instrucciones"
    private void HandleCaptured() { posing = true; StartCoroutine(Abducted()); }
    private void HandleFell() { posing = true; StartCoroutine(Fall()); }
    private void HandleBurned() { posing = true; StartCoroutine(Burn()); }

    // OnLevelLost llega en todas las derrotas; solo animamos si no hay otra animación
    // (es decir, cuando se ha quedado sin instrucciones)
    private void HandleLost(string reason)
    {
        if (posing) return;
        posing = true;
        StartCoroutine(LookAround());
    }

    // Para probar las animaciones sin tener que perder de verdad:
    // en Play, clic en los ⋮ del componente RobotView y elegir la prueba
    [ContextMenu("Probar: susto")] private void TestScared() => HandleSpotted(null);
    [ContextMenu("Probar: abducción")] private void TestAbducted() => HandleCaptured();
    [ContextMenu("Probar: caída")] private void TestFall() => HandleFell();
    [ContextMenu("Probar: láser")] private void TestBurn() => HandleBurned();
    [ContextMenu("Probar: sin instrucciones")] private void TestLost() => HandleLost("");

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

    // Choca contra la pared y se marea: la cabeza da vueltas y salen estrellitas
    private IEnumerator Bump()
    {
        // 1. Se da el golpe: avanza un poco y vuelve
        Vector3 start = transform.position;
        Vector3 forward = transform.forward * 0.15f;
        for (float t = 0f; t < 1f; t += Time.deltaTime / moveTime)
        {
            transform.position = start + forward * Mathf.Sin(t * Mathf.PI);
            yield return null;
        }
        transform.position = start;

        // 2. Se marea: la cabeza se tambalea en círculo y las estrellas giran encima
        stars.SetActive(true);
        float dizzyTime = 0.8f;
        for (float t = 0f; t < dizzyTime; t += Time.deltaTime)
        {
            float a = t * 15f;   // ángulo que va creciendo: da vueltas
            head.localRotation = Quaternion.Euler(Mathf.Sin(a) * 10f, 0f, Mathf.Cos(a) * 10f);
            stars.transform.Rotate(0f, 360f * Time.deltaTime, 0f);   // una vuelta por segundo
            yield return null;
        }
        head.localRotation = Quaternion.identity;
        stars.SetActive(false);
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

    // Susto: los ojos se agrandan y se ponen amarillos, y echa la cabeza atrás
    private IEnumerator Scared()
    {
        Color yellow = new Color(1f, 0.82f, 0.25f);
        SetLights(yellow);
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.7f)
        {
            float k = Mathf.Sin(t * Mathf.PI);                 // 0 → 1 → 0
            eyeL.localScale = eyeScale * (1f + k * 0.8f);
            eyeR.localScale = eyeScale * (1f + k * 0.8f);
            head.localRotation = Quaternion.Euler(-15f * k, 0f, 0f);
            yield return null;
        }
        eyeL.localScale = eyeScale;
        eyeR.localScale = eyeScale;
        head.localRotation = Quaternion.identity;
        SetLights(lightColor);
    }

    // Atrapado por un dron: un anillo rojo le escanea de arriba abajo y ¡puff!, desaparece
    private IEnumerator Abducted()
    {
        yield return new WaitForSeconds(moveTime);   // que termine su último paso
        SetLights(new Color(1f, 0.23f, 0.23f));
        scanRing.gameObject.SetActive(true);

        for (float t = 0f; t < 1.5f; t += Time.deltaTime)
        {
            // PingPong va de 0 a 0.9 y vuelve: el anillo sube y baja por el cuerpo
            float y = 0.05f + Mathf.PingPong(t * 2.4f, 0.9f);
            scanRing.localPosition = new Vector3(0f, y, 0f);
            model.localPosition = new Vector3(Mathf.Sin(t * 50f) * 0.01f, 0f, 0f);   // tiembla
            yield return null;
        }

        scanRing.gameObject.SetActive(false);
        puff.Play();
        model.gameObject.SetActive(false);   // desaparece
    }

    // Se cae del tablero: llega al borde, agita los brazos y cae dando vueltas
    private IEnumerator Fall()
    {
        Vector3 forward = transform.forward;
        Vector3 start = transform.position;
        Vector3 edge = start + forward * 0.6f;

        // 1. Llega al borde
        for (float t = 0f; t < 1f; t += Time.deltaTime / moveTime)
        {
            transform.position = Vector3.Lerp(start, edge, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }

        // 2. Se da cuenta y agita los brazos
        for (float t = 0f; t < 0.5f; t += Time.deltaTime)
        {
            Flail(t);
            yield return null;
        }

        // 3. Caída libre: cada vez cae más rápido (como la gravedad) y da vueltas
        float speed = 0f;
        for (float t = 0f; t < 1.5f; t += Time.deltaTime)
        {
            speed += 9.8f * Time.deltaTime;
            transform.position += (Vector3.down * speed + forward * 0.8f) * Time.deltaTime;
            model.Rotate(300f * Time.deltaTime, 0f, 120f * Time.deltaTime);
            Flail(t);
            yield return null;
        }
    }

    // Le da el láser: las luces parpadean, se queda negro, sale humo y se le cae la cabeza
    private IEnumerator Burn()
    {
        yield return new WaitForSeconds(moveTime);   // que termine de entrar en la casilla

        // 1. Parpadeo rojo
        Color red = new Color(1f, 0.23f, 0.23f);
        for (int i = 0; i < 4; i++)
        {
            SetLights(red);
            yield return new WaitForSeconds(0.07f);
            SetLights(Color.black);
            yield return new WaitForSeconds(0.07f);
        }

        // 2. Quemado: todas las piezas en negro y humo
        foreach (Renderer r in parts)
        {
            r.material.SetColor("_BaseColor", new Color(0.12f, 0.11f, 0.11f));
            r.material.DisableKeyword("_EMISSION");   // los ojos se apagan
        }
        smoke.Play();

        // 3. Se le cae la cabeza hacia un lado y los brazos quedan colgando
        Vector3 headEnd = headStartPosition + new Vector3(0.3f, -0.45f, 0f);
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.5f)
        {
            float k = t * t;   // empieza despacio y acelera (como si cayera)
            head.localPosition = Vector3.Lerp(headStartPosition, headEnd, k);
            head.localRotation = Quaternion.Euler(0f, 0f, -80f * k);
            shoulderL.localRotation = Quaternion.Euler(25f * t, 0f, 10f * t);
            shoulderR.localRotation = Quaternion.Euler(25f * t, 0f, -10f * t);
            yield return null;
        }
    }

    // Sin instrucciones: mira a un lado y a otro y se encoge de hombros ("¿y ahora qué?")
    private IEnumerator LookAround()
    {
        yield return new WaitForSeconds(moveTime);
        for (float t = 0f; t < 1f; t += Time.deltaTime / 1.2f)
        {
            head.localRotation = Quaternion.Euler(0f, Mathf.Sin(t * Mathf.PI * 2f) * 40f, 0f);
            float shrug = Mathf.Sin(t * Mathf.PI) * 25f;
            shoulderL.localRotation = Quaternion.Euler(0f, 0f, -shrug);
            shoulderR.localRotation = Quaternion.Euler(0f, 0f, shrug);
            yield return null;
        }
        head.localRotation = Quaternion.identity;
        shoulderL.localRotation = Quaternion.identity;
        shoulderR.localRotation = Quaternion.identity;
    }

    // ---------- Ayudas ----------

    // Agitar los brazos muy rápido (para la caída)
    private void Flail(float t)
    {
        float a = Mathf.Sin(t * 40f) * 80f;
        shoulderL.localRotation = Quaternion.Euler(a, 0f, -60f);
        shoulderR.localRotation = Quaternion.Euler(-a, 0f, 60f);
    }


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
