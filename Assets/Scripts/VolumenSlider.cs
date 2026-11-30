using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class VolumenSlider : MonoBehaviour
{
    Slider slider;

    void Awake()
    {
        slider = GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.onValueChanged.AddListener(Cambiar);
    }

    void OnEnable()
    {
        float v = MusicaManager.Instancia != null
            ? MusicaManager.Instancia.VolumenMusica
            : PlayerPrefs.GetFloat("volumen_musica", 1f);
        slider.SetValueWithoutNotify(v);
    }

    void Cambiar(float v)
    {
        if (MusicaManager.Instancia != null) MusicaManager.Instancia.VolumenMusica = v;
        else PlayerPrefs.SetFloat("volumen_musica", v);
    }
}
