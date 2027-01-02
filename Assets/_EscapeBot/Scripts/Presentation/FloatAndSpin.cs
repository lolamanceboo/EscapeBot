using UnityEngine;

// Hace que un objeto gire y flote arriba y abajo. Se usa en las pilas.
public class FloatAndSpin : MonoBehaviour
{
    [SerializeField] private float spinSpeed = 90f;      // grados por segundo
    [SerializeField] private float floatHeight = 0.06f;  // cuánto sube y baja
    [SerializeField] private float floatSpeed = 2f;      // lo rápido que sube y baja

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.localPosition;
    }

    private void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f);

        // Mathf.Sin va de -1 a 1 y vuelta: sube y baja suavemente
        float offset = Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        transform.localPosition = startPosition + Vector3.up * offset;
    }
}