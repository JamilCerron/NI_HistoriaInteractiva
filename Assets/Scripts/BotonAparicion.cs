using System.Collections;
using UnityEngine;

/// <summary>
/// Hace que un botón aparezca con un fade y subiendo un poquito cada vez que se activa.
/// Si hay varios botones seguidos (en un mismo contenedor), aparecen uno tras otro.
/// Funciona aunque el juego esté en pausa (usa tiempo sin escala).
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class BotonAparicion : MonoBehaviour
{
    [Tooltip("Espera antes de que aparezca el primer botón")]
    public float retrasoInicial = 0.2f;
    [Tooltip("Espera extra entre un botón y el siguiente")]
    public float retrasoEntreBotones = 0.12f;
    public float duracion = 0.4f;
    [Tooltip("Cuánto sube el texto al aparecer")]
    public float desplazamiento = 18f;

    CanvasGroup grupo;
    RectTransform contenido;
    Vector2 posContenido;
    bool animando;

    void Awake()
    {
        grupo = GetComponent<CanvasGroup>();
        // movemos los hijos (texto), no el botón, para no pelear con los Layout Groups
        if (transform.childCount > 0) contenido = transform.GetChild(0) as RectTransform;
    }

    void OnEnable()
    {
        grupo.alpha = 0f;
        StartCoroutine(Aparecer());
    }

    void OnDisable()
    {
        if (contenido != null && animando) contenido.anchoredPosition = posContenido;
        animando = false;
        grupo.alpha = 1f;
    }

    int Indice()
    {
        int i = 0;
        var padre = transform.parent;
        if (padre == null) return 0;
        for (int k = 0; k < padre.childCount; k++)
        {
            var h = padre.GetChild(k);
            if (h == transform) break;
            if (h.gameObject.activeSelf && h.GetComponent<BotonAparicion>() != null) i++;
        }
        return i;
    }

    IEnumerator Aparecer()
    {
        // esperar un frame para que el Layout Group acomode los botones nuevos
        yield return null;
        Canvas.ForceUpdateCanvases();
        if (contenido != null) posContenido = contenido.anchoredPosition;
        animando = true;
        float espera = retrasoInicial + Indice() * retrasoEntreBotones;
        float t = 0f;
        while (t < espera) { t += Time.unscaledDeltaTime; yield return null; }

        t = 0f;
        while (t < duracion)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.SmoothStep(0f, 1f, t / duracion);
            grupo.alpha = k;
            if (contenido != null)
                contenido.anchoredPosition = posContenido + new Vector2(0f, -desplazamiento * (1f - k));
            yield return null;
        }
        grupo.alpha = 1f;
        if (contenido != null) contenido.anchoredPosition = posContenido;
        animando = false;
    }
}
