using System.Collections;
using System.Collections.Generic;
using SimpleTwineDialogue;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class MaquinaDeEscribir : MonoBehaviour
{
    public TextAdventure textAdventure;
    [Tooltip("Letras por segundo")]
    public float velocidad = 45f;
    [Tooltip("Pausa extra en puntos, comas y signos")]
    public float pausaPuntuacion = 0.12f;

    TextMeshProUGUI texto;
    CanvasGroup grupoOpciones;
    Coroutine rutina;
    bool completar;

    void Awake()
    {
        if (textAdventure == null) textAdventure = FindFirstObjectByType<TextAdventure>();
        if (textAdventure == null) { enabled = false; return; }
        texto = textAdventure.passageText;
        if (textAdventure.choiceButtonContainer != null)
        {
            var go = textAdventure.choiceButtonContainer.gameObject;
            grupoOpciones = go.GetComponent<CanvasGroup>();
            if (grupoOpciones == null) grupoOpciones = go.AddComponent<CanvasGroup>();
        }
    }

    void OnEnable()
    {
        if (textAdventure != null) textAdventure.OnPassageDisplayed += AlMostrarPassage;
    }

    void OnDisable()
    {
        if (textAdventure != null) textAdventure.OnPassageDisplayed -= AlMostrarPassage;
        if (rutina != null) Terminar();
    }

    void AlMostrarPassage(TweeParser.Passage passage)
    {
        if (rutina != null) StopCoroutine(rutina);
        rutina = StartCoroutine(Escribir());
    }

    IEnumerator Escribir()
    {
        completar = false;
        MostrarOpciones(false);
        texto.maxVisibleCharacters = 0;
        texto.ForceMeshUpdate();
        int total = texto.textInfo.characterCount;

        yield return null;

        float acumulado = 0f;
        int visibles = 0;
        while (visibles < total && !completar)
        {
            if (Time.timeScale > 0f && Toco()) break;

            acumulado += Time.deltaTime * velocidad;
            while (acumulado >= 1f && visibles < total)
            {
                acumulado -= 1f;
                visibles++;
                char c = texto.textInfo.characterInfo[visibles - 1].character;
                if (c == '.' || c == ',' || c == '?' || c == '!' || c == ':' || c == ';')
                {
                    texto.maxVisibleCharacters = visibles;
                    acumulado = 0f;
                    float t = 0f;
                    while (t < pausaPuntuacion && !completar)
                    {
                        if (Time.timeScale > 0f && Toco()) { completar = true; break; }
                        t += Time.deltaTime;
                        yield return null;
                    }
                    break;
                }
            }
            texto.maxVisibleCharacters = visibles;
            yield return null;
        }
        Terminar();
    }

    void Terminar()
    {
        texto.maxVisibleCharacters = 99999;
        MostrarOpciones(true);
        rutina = null;
    }

    void MostrarOpciones(bool si)
    {
        if (grupoOpciones == null) return;
        grupoOpciones.alpha = si ? 1f : 0f;
        grupoOpciones.interactable = si;
        grupoOpciones.blocksRaycasts = si;
        if (!si) return;
        foreach (Transform b in grupoOpciones.transform)
        {
            if (!b.gameObject.activeSelf) continue;
            b.gameObject.SetActive(false);
            b.gameObject.SetActive(true);
        }
    }

    public void Completar() => completar = true;

    static readonly List<RaycastResult> resultados = new List<RaycastResult>();

    static bool SobreBoton(Vector2 posicion)
    {
        var es = EventSystem.current;
        if (es == null) return false;
        var datos = new PointerEventData(es) { position = posicion };
        resultados.Clear();
        es.RaycastAll(datos, resultados);
        foreach (var r in resultados)
            if (r.gameObject.GetComponentInParent<Selectable>() != null) return true;
        return false;
    }

    static bool Toco()
    {
#if ENABLE_INPUT_SYSTEM
        var p = Pointer.current;
        if (p != null && p.press.wasPressedThisFrame) return !SobreBoton(p.position.ReadValue());
        var k = Keyboard.current;
        return k != null && (k.spaceKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame);
#else
        if (Input.GetMouseButtonDown(0)) return !SobreBoton(Input.mousePosition);
        return Input.GetKeyDown(KeyCode.Space);
#endif
    }
}
