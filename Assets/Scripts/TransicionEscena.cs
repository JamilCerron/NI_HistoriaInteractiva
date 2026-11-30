using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TransicionEscena : MonoBehaviour
{
    public static TransicionEscena Instancia { get; private set; }

    public float duracion = 0.5f;

    CanvasGroup grupo;
    bool cargando;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void CrearAlIniciar()
    {
        if (Instancia != null) return;
        var go = new GameObject("TransicionEscena");
        go.AddComponent<TransicionEscena>();
    }

    public static void Cargar(string escena)
    {
        if (Instancia == null) { SceneManager.LoadScene(escena); return; }
        Instancia.CargarConFundido(escena);
    }

    void Awake()
    {
        if (Instancia != null && Instancia != this) { Destroy(gameObject); return; }
        Instancia = this;
        DontDestroyOnLoad(gameObject);

        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;
        gameObject.AddComponent<GraphicRaycaster>();
        grupo = gameObject.AddComponent<CanvasGroup>();

        var negro = new GameObject("Negro", typeof(RectTransform));
        negro.transform.SetParent(transform, false);
        var rt = (RectTransform)negro.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        negro.AddComponent<Image>().color = Color.black;

        Poner(1f);
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    void Start()
    {
        if (Instancia != this || cargando) return;
        StopAllCoroutines();
        StartCoroutine(Fundido(grupo.alpha, 0f, null));
    }

    void OnDestroy()
    {
        if (Instancia != this) return;
        SceneManager.sceneLoaded -= AlCargarEscena;
        Instancia = null;
    }

    void AlCargarEscena(UnityEngine.SceneManagement.Scene escena, LoadSceneMode modo)
    {
        cargando = false;
        StopAllCoroutines();
        StartCoroutine(Fundido(1f, 0f, null));
    }

    void CargarConFundido(string escena)
    {
        if (cargando) return;
        cargando = true;
        StopAllCoroutines();
        StartCoroutine(Fundido(grupo.alpha, 1f, escena));
    }

    IEnumerator Fundido(float desde, float hasta, string escena)
    {
        Poner(desde);
        float t = 0f;
        while (t < duracion)
        {
            t += Time.unscaledDeltaTime;
            Poner(Mathf.Lerp(desde, hasta, Mathf.SmoothStep(0f, 1f, t / duracion)));
            yield return null;
        }
        Poner(hasta);
        if (escena != null) SceneManager.LoadScene(escena);
    }

    void Poner(float alpha)
    {
        grupo.alpha = alpha;
        bool tapa = alpha > 0.01f;
        grupo.blocksRaycasts = tapa;
        grupo.interactable = tapa;
    }
}
