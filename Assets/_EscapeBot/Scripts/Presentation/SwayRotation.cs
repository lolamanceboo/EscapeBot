using UnityEngine;

// Gira un objeto a un lado y a otro, despacio (las cámaras de vigilancia).
// Solo es decoración: no tiene nada que ver con las reglas del juego.
public class SwayRotation : MonoBehaviour
{
    [SerializeField] private float angle = 40f;   // cuántos grados gira hacia cada lado
    [SerializeField] private float speed = 0.8f;  // lo rápido que va y vuelve

    private Quaternion startRotation;

    private void Start()
    {
        startRotation = transform.localRotation;
    }

    private void Update()
    {
        // Mathf.Sin va de -1 a 1 y vuelta: de un lado a otro sin parar
        float y = Mathf.Sin(Time.time * speed) * angle;
        transform.localRotation = startRotation * Quaternion.Euler(0f, y, 0f);
    }
}