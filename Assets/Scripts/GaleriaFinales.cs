using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Pantalla de "Finales" del menú: una tarjeta por final.
/// Bloqueado: candado y "???". Desbloqueado: nombre y descripción.
/// </summary>
public class GaleriaFinales : MonoBehaviour
{
    [Tooltip("Tarjeta modelo (desactivada). Se copia una por cada final")]
    public RectTransform tarjetaModelo;
    public RectTransform contenedor;
    public TextMeshProUGUI contador;
    public Button botonVolver;
    public float duracionFade = 0.35f;

    CanvasGroup grupo;
    readonly List<GameObject> tarjetas = new List<GameObject>();

    void Awake()
    {
        grupo = GetComponent<CanvasGroup>();
        if (botonVolver != null) botonVolver.onClick.AddListener(Cerrar);
        if (tarjetaModelo != null) tarjetaModelo.gameObject.SetActive(false);
        grupo.alpha = 0f;
        grupo.blocksRaycasts = false;
        gameObject.SetActive(false);
    }

    public void Abrir()
    {
        gameObject.SetActive(true);
        transform.SetAsLastSibling();
        Construir();
        StopAllCoroutines();
        StartCoroutine(Fade(0f, 1f, false));
    }

    public void Cerrar()
    {
        StopAllCoroutines();
        StartCoroutine(Fade(grupo.alpha, 0f, true));
    }

    void Construir()
    {
        foreach (var t in tarjetas) Destroy(t);
        tarjetas.Clear();

        foreach (var f in FinalesData.Todos)
        {
            var go = Instantiate(tarjetaModelo.gameObject, contenedor);
            go.SetActive(true);
            bool abierto = FinalesData.EstaDesbloqueado(f);

            Texto(go, "Etiqueta").text = f.etiqueta;
            Texto(go, "Nombre").text = abierto ? f.nombre : "???";
            Texto(go, "Descripcion").text = abierto ? f.descripcion : "Sigue jugando para descubrir este final.";
            var candado = go.transform.Find("Candado");
            if (candado != null) candado.gameObject.SetActive(!abierto);

            var cg = go.GetComponent<CanvasGroup>();
            if (cg != null) cg.alpha = abierto ? 1f : 0.55f;
            tarjetas.Add(go);
        }

        if (contador != null)
            contador.text = FinalesData.CantidadDesbloqueados() + " / " + FinalesData.Todos.Length + " desbloqueados";
    }

    static TextMeshProUGUI Texto(GameObject tarjeta, string nombre)
    {
        var t = tarjeta.transform.Find(nombre);
        return t != null ? t.GetComponent<TextMeshProUGUI>() : null;
    }

    IEnumerator Fade(float desde, float hasta, bool desactivarAlFinal)
    {
        grupo.blocksRaycasts = hasta > 0f;
        float t = 0f;
        while (t < duracionFade)
        {
            t += Time.unscaledDeltaTime;
            grupo.alpha = Mathf.Lerp(desde, hasta, Mathf.SmoothStep(0f, 1f, t / duracionFade));
            yield return null;
        }
        grupo.alpha = hasta;
        if (desactivarAlFinal) gameObject.SetActive(false);
    }
}
