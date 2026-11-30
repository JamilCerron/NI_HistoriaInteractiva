using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class IndicadorMenu : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    const string Marca = "—  ";
    const string MarcaFin = "  —";

    TextMeshProUGUI texto;
    string original;

    void Awake()
    {
        texto = GetComponentInChildren<TextMeshProUGUI>(true);
        if (texto != null) original = texto.text;
    }

    void Mostrar(bool si)
    {
        if (texto == null) return;
        texto.text = si ? Marca + original + MarcaFin : original;
    }

    public void OnPointerEnter(PointerEventData e) => Mostrar(true);
    public void OnPointerExit(PointerEventData e) => Mostrar(false);
    public void OnPointerDown(PointerEventData e) => Mostrar(true);
    public void OnPointerUp(PointerEventData e)
    {
        if (e.pointerId >= 0) Mostrar(false);
    }

    void OnDisable() => Mostrar(false);
}
