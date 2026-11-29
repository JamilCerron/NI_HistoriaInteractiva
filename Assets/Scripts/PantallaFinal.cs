using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Pantalla que aparece con un fundido al llegar a un final:
/// "FINAL 5" / nombre / descripción / "Nuevo final desbloqueado" / botones.
/// </summary>
public class PantallaFinal : MonoBehaviour
{
    public CanvasGroup grupo;
    public TextMeshProUGUI etiqueta;
    public TextMeshProUGUI nombre;
    public TextMeshProUGUI descripcion;
    public TextMeshProUGUI aviso;          // "Nuevo final desbloqueado"
    public Button botonReiniciar;
    public Button botonMenu;
    public string escenaMenu = "MainMenu";
    public float duracionFade = 1.2f;

    System.Action alReiniciar;

    void Awake()
    {
        if (grupo == null) grupo = GetComponent<CanvasGroup>();
        if (botonReiniciar != null) botonReiniciar.onClick.AddListener(Reiniciar);
        if (botonMenu != null) botonMenu.onClick.AddListener(IrAlMenu);
        Ocultar();
    }

    public void Mostrar(FinalesData.Final final, bool esNuevo, System.Action reiniciar)
    {
        alReiniciar = reiniciar;
        etiqueta.text = final.etiqueta;
        nombre.text = final.nombre;
        descripcion.text = final.descripcion;
        if (aviso != null)
            aviso.text = esNuevo
                ? "Nuevo final desbloqueado  ·  " + FinalesData.CantidadDesbloqueados() + " / " + FinalesData.Todos.Length
                : FinalesData.CantidadDesbloqueados() + " / " + FinalesData.Todos.Length + " finales";
        gameObject.SetActive(true);
        transform.SetAsLastSibling();
        StopAllCoroutines();
        StartCoroutine(Fundido());
    }

    public void Ocultar()
    {
        if (grupo != null) { grupo.alpha = 0f; grupo.blocksRaycasts = false; grupo.interactable = false; }
        gameObject.SetActive(false);
    }

    IEnumerator Fundido()
    {
        grupo.blocksRaycasts = true;
        grupo.interactable = true;
        float t = 0f;
        while (t < duracionFade)
        {
            t += Time.unscaledDeltaTime;
            grupo.alpha = Mathf.SmoothStep(0f, 1f, t / duracionFade);
            yield return null;
        }
        grupo.alpha = 1f;
    }

    void Reiniciar()
    {
        Ocultar();
        alReiniciar?.Invoke();
    }

    void IrAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaMenu);
    }
}
