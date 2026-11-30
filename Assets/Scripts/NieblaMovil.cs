using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Desplaza lentamente una textura de niebla (RawImage) hacia los lados.
/// La textura debe tener Wrap Mode = Repeat.
/// </summary>
[RequireComponent(typeof(RawImage))]
public class NieblaMovil : MonoBehaviour
{
    [Tooltip("Cuánto avanza por segundo (1 = una vuelta completa de la textura)")]
    public float velocidad = 0.01f;
    [Tooltip("Cuántas veces se repite la textura a lo ancho de la pantalla")]
    public float repeticiones = 1.2f;
    [Tooltip("Cuánto sube y baja la niebla (0 = nada)")]
    public float ondulacion = 0.015f;

    RawImage img;
    float desfase;

    void Awake()
    {
        img = GetComponent<RawImage>();
        desfase = Random.value * 10f;
    }

    void Update()
    {
        float t = Time.unscaledTime;
        var r = img.uvRect;
        r.width = repeticiones;
        r.x = (t * velocidad + desfase) % 1f;
        r.y = Mathf.Sin(t * 0.2f + desfase) * ondulacion;
        img.uvRect = r;
    }
}
