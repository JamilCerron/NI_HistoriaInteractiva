using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicaManager : MonoBehaviour
{
    [System.Serializable]
    public class SonidoFondo
    {
        [Tooltip("Nombre del fondo, igual que en Twine sin 'fondo-'. Ej: cueva")]
        public string etiqueta;
        public AudioClip clip;
        [Range(0f, 1f)] public float volumen = 1f;
    }

    public static MusicaManager Instancia { get; private set; }

    [Header("Menú, créditos y finales (un solo sonido)")]
    public AudioClip musicaMenu;
    [Range(0f, 1f)] public float volumenMenu = 0.7f;
    [Tooltip("Escenas donde suena la música del menú")]
    public string[] escenasDeMenu = { "MainMenu", "Creditos" };

    [Header("Un sonido por fondo")]
    public List<SonidoFondo> sonidosFondo = new List<SonidoFondo>();
    [Tooltip("Si un fondo no tiene sonido: activado = silencio; desactivado = sigue sonando el anterior")]
    public bool silencioSiNoHaySonido = false;

    [Header("General")]
    [Range(0f, 1f)] public float volumenGeneral = 1f;
    [Tooltip("Segundos que tarda en pasar de un sonido a otro")]
    public float duracionFundido = 1.5f;

    AudioSource[] fuentes;
    AudioClip clipActual;
    float volumenClip;
    const string ClaveVolumen = "volumen_musica";
    string ultimoFondo;
    Coroutine rutina;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void CrearAlIniciar()
    {
        if (Instancia != null) return;
        var prefab = Resources.Load<MusicaManager>("MusicaManager");
        if (prefab == null) return;
        var m = Instantiate(prefab);
        m.name = "MusicaManager";
    }

    void Awake()
    {
        if (Instancia != null && Instancia != this) { Destroy(gameObject); return; }
        Instancia = this;
        DontDestroyOnLoad(gameObject);
        volumenGeneral = PlayerPrefs.GetFloat(ClaveVolumen, volumenGeneral);
        fuentes = new[] { NuevaFuente(), NuevaFuente() };
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    void Start()
    {
        if (Instancia != this) return;
        AlCargarEscena(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    void OnDestroy()
    {
        if (Instancia != this) return;
        SceneManager.sceneLoaded -= AlCargarEscena;
        Instancia = null;
    }

    AudioSource NuevaFuente()
    {
        var s = gameObject.AddComponent<AudioSource>();
        s.loop = true;
        s.playOnAwake = false;
        s.volume = 0f;
        s.spatialBlend = 0f;
        s.ignoreListenerPause = true;
        return s;
    }

    void AlCargarEscena(UnityEngine.SceneManagement.Scene escena, LoadSceneMode modo)
    {
        if (EsEscenaDeMenu(escena.name))
        {
            TocarMenu();
        }
        else
        {
            ultimoFondo = null;
            if (clipActual == musicaMenu) Detener();
        }
    }

    bool EsEscenaDeMenu(string nombre)
    {
        foreach (var e in escenasDeMenu)
            if (string.Equals(e, nombre, System.StringComparison.OrdinalIgnoreCase)) return true;
        return false;
    }

    public float VolumenMusica
    {
        get => volumenGeneral;
        set
        {
            volumenGeneral = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(ClaveVolumen, volumenGeneral);
            if (rutina == null)
                foreach (var f in fuentes)
                    if (f.clip != null && f.clip == clipActual) f.volume = volumenClip * volumenGeneral;
        }
    }

    public void TocarMenu()
    {
        Tocar(musicaMenu, volumenMenu);
    }

    public void TocarFondo(string etiqueta)
    {
        ultimoFondo = etiqueta;
        var s = Buscar(etiqueta);
        if (s != null && s.clip != null) Tocar(s.clip, s.volumen);
        else if (silencioSiNoHaySonido) Detener();
    }

    public void VolverAlFondo()
    {
        if (!string.IsNullOrEmpty(ultimoFondo)) TocarFondo(ultimoFondo);
    }

    public void Detener()
    {
        Tocar(null, 0f);
    }

    SonidoFondo Buscar(string etiqueta)
    {
        foreach (var s in sonidosFondo)
            if (string.Equals(s.etiqueta, etiqueta, System.StringComparison.OrdinalIgnoreCase)) return s;
        return null;
    }

    void Tocar(AudioClip clip, float volumen)
    {
        if (clip == clipActual && clip != null) return;
        clipActual = clip;
        if (rutina != null) StopCoroutine(rutina);
        volumenClip = volumen;
        rutina = StartCoroutine(Fundido(clip));
    }

    IEnumerator Fundido(AudioClip clip)
    {
        AudioSource destino = null;
        if (clip != null)
        {
            foreach (var f in fuentes) if (f.clip == clip) destino = f;
            if (destino == null)
            {
                destino = fuentes[0].volume <= fuentes[1].volume ? fuentes[0] : fuentes[1];
                destino.clip = clip;
                destino.volume = 0f;
                destino.Play();
            }
            else if (!destino.isPlaying) destino.Play();
        }

        var inicio = new float[fuentes.Length];
        for (int i = 0; i < fuentes.Length; i++) inicio[i] = fuentes[i].volume;

        float t = 0f;
        while (t < duracionFundido)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.SmoothStep(0f, 1f, t / duracionFundido);
            float meta = volumenClip * volumenGeneral;
            for (int i = 0; i < fuentes.Length; i++)
                fuentes[i].volume = Mathf.Lerp(inicio[i], fuentes[i] == destino ? meta : 0f, k);
            yield return null;
        }

        foreach (var f in fuentes)
        {
            if (f == destino) { f.volume = volumenClip * volumenGeneral; continue; }
            f.volume = 0f;
            f.Stop();
            f.clip = null;
        }
        rutina = null;
    }
}
