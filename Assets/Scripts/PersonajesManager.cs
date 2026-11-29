using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SimpleTwineDialogue
{
    /// <summary>
    /// Muestra los sprites de los personajes estilo novela visual.
    ///
    /// Cómo se usa:
    /// En el .twee (o en Twine, con "Tag" en cada passage) se ponen etiquetas con
    /// los nombres de los personajes que deben estar en pantalla:
    ///
    ///   :: Charla [pablo azrael] {"position":"1450,1400","size":"100,100"}
    ///
    /// Cada personaje tiene un lado (izquierda / derecha) configurado en la lista de abajo.
    /// Si un passage no tiene etiquetas de personaje, los sprites se desvanecen.
    /// Si el mismo personaje sigue en el siguiente passage, se queda quieto (no parpadea).
    /// </summary>
    public class PersonajesManager : MonoBehaviour
    {
        public enum Lado { Izquierda, Derecha }

        [System.Serializable]
        public class Personaje
        {
            [Tooltip("Nombre que se usa como etiqueta en Twine (sin mayúsculas ni tildes, ej: espantapajaros)")]
            public string etiqueta;
            public Sprite sprite;
            public Lado lado = Lado.Derecha;
            [Tooltip("Voltear el sprite horizontalmente (para que mire hacia el centro)")]
            public bool voltear;
            [Tooltip("Tamaño del personaje (1 = normal, 0.8 = más chico, 1.2 = más grande)")]
            public float escala = 1f;
        }

        [Header("Referencias")]
        public TextAdventure textAdventure;
        public Image slotIzquierda;
        public Image slotDerecha;

        [Header("Personajes")]
        public List<Personaje> personajes = new List<Personaje>();

        [Header("Protagonismo")]
        [Tooltip("Cuando hay alguien a la derecha, el personaje de la izquierda (Pablo) se achica y se oscurece un poco")]
        public bool atenuarIzquierdaConCompania = true;
        [Range(0.5f, 1f)] public float escalaSecundario = 0.85f;
        [Range(0f, 1f)] public float brilloSecundario = 0.7f;

        [Header("Fade")]
        [Tooltip("Duración del fade en segundos")]
        public float duracionFade = 0.35f;
        [Tooltip("Cuánto se desliza el sprite al aparecer (en unidades del Canvas). 0 = solo fade")]
        public float deslizamiento = 40f;
        [Tooltip("Opacidad final del sprite. Bájala si el texto blanco no se lee encima del personaje")]
        [Range(0f, 1f)] public float opacidadMaxima = 1f;

        private class EstadoSlot
        {
            public Image imagen;
            public CanvasGroup grupo;
            public Vector2 posicionBase;
            public Vector2 tamanoCaja;       // tamaño máximo que puede ocupar el sprite
            public float direccionEntrada;   // -1 entra desde la izquierda, 1 desde la derecha
            public Personaje actual;         // el sprite que tiene puesto ahora
            public Personaje objetivo;       // el que debería quedar al terminar la transición
            public Coroutine rutina;
            public bool volteado;
            public float enfasis = 1f;       // 1 = protagonista, 0 = secundario
        }

        private EstadoSlot izq, der;

        void Awake()
        {
            if (textAdventure == null) textAdventure = FindFirstObjectByType<TextAdventure>();
            izq = PrepararSlot(slotIzquierda, -1f);
            der = PrepararSlot(slotDerecha, 1f);
        }

        void OnEnable()
        {
            if (textAdventure != null) textAdventure.OnPassageDisplayed += AlMostrarPassage;
        }

        void OnDisable()
        {
            if (textAdventure != null) textAdventure.OnPassageDisplayed -= AlMostrarPassage;
        }

        EstadoSlot PrepararSlot(Image img, float direccion)
        {
            if (img == null) return null;
            var grupo = img.GetComponent<CanvasGroup>();
            if (grupo == null) grupo = img.gameObject.AddComponent<CanvasGroup>();
            grupo.alpha = 0f;
            grupo.blocksRaycasts = false;
            grupo.interactable = false;
            img.raycastTarget = false;
            img.preserveAspect = false; // el tamaño lo ajustamos nosotros (ver AjustarTamano)
            img.enabled = false;
            return new EstadoSlot
            {
                imagen = img,
                grupo = grupo,
                posicionBase = img.rectTransform.anchoredPosition,
                tamanoCaja = img.rectTransform.sizeDelta,
                direccionEntrada = direccion
            };
        }

        void Update()
        {
            if (izq == null) return;
            bool secundario = atenuarIzquierdaConCompania && der != null && der.objetivo != null;
            float objetivo = secundario ? 0f : 1f;
            if (!Mathf.Approximately(izq.enfasis, objetivo))
            {
                izq.enfasis = Mathf.MoveTowards(izq.enfasis, objetivo, Time.unscaledDeltaTime / Mathf.Max(0.01f, duracionFade));
                AplicarEnfasis(izq);
            }
        }

        // Escala y brillo según el protagonismo, respetando el volteo
        void AplicarEnfasis(EstadoSlot slot)
        {
            float k = Mathf.SmoothStep(0f, 1f, slot.enfasis);
            float s = Mathf.Lerp(escalaSecundario, 1f, k);
            float b = Mathf.Lerp(brilloSecundario, 1f, k);
            slot.imagen.rectTransform.localScale = new Vector3(slot.volteado ? -s : s, s, 1f);
            slot.imagen.color = new Color(b, b, b, 1f);
        }

        void AlMostrarPassage(TweeParser.Passage passage)
        {
            Personaje paraIzq = null, paraDer = null;

            if (passage.Tags != null)
            {
                foreach (var tag in passage.Tags)
                {
                    var p = Buscar(tag);
                    if (p == null) continue; // etiquetas que no son personajes se ignoran
                    if (p.lado == Lado.Izquierda) { if (paraIzq == null) paraIzq = p; }
                    else { if (paraDer == null) paraDer = p; }
                }
            }

            Cambiar(izq, paraIzq);
            Cambiar(der, paraDer);
        }

        Personaje Buscar(string etiqueta)
        {
            foreach (var p in personajes)
                if (string.Equals(p.etiqueta, etiqueta, System.StringComparison.OrdinalIgnoreCase))
                    return p;
            return null;
        }

        void Cambiar(EstadoSlot slot, Personaje nuevo)
        {
            if (slot == null) return;
            if (slot.objetivo == nuevo) return; // mismo personaje: no hacer nada
            slot.objetivo = nuevo;

            if (slot.rutina != null) StopCoroutine(slot.rutina);
            slot.rutina = StartCoroutine(Transicion(slot, nuevo));
        }

        IEnumerator Transicion(EstadoSlot slot, Personaje nuevo)
        {
            // Si vuelve el mismo que ya estaba puesto (clics rápidos), solo se termina de mostrar
            if (nuevo != null && nuevo == slot.actual && slot.imagen.enabled)
            {
                yield return Fade(slot, slot.grupo.alpha, opacidadMaxima, true);
                slot.rutina = null;
                yield break;
            }

            // 1) Desvanecer al que está (si hay alguien visible)
            if (slot.grupo.alpha > 0f)
                yield return Fade(slot, slot.grupo.alpha, 0f, false);

            slot.actual = nuevo;
            if (nuevo == null || nuevo.sprite == null)
            {
                slot.imagen.enabled = false;
                yield break;
            }

            // 2) Poner el nuevo sprite y hacerlo aparecer
            slot.imagen.enabled = true;
            slot.imagen.sprite = nuevo.sprite;
            AjustarTamano(slot, nuevo.sprite, nuevo.escala <= 0f ? 1f : nuevo.escala);
            slot.volteado = nuevo.voltear;
            AplicarEnfasis(slot);

            yield return Fade(slot, 0f, opacidadMaxima, true);
            slot.rutina = null;
        }

        // Encaja el sprite dentro de la caja del slot sin deformarlo, apoyado abajo
        void AjustarTamano(EstadoSlot slot, Sprite sprite, float multiplicador)
        {
            var r = sprite.rect;
            float escala = Mathf.Min(slot.tamanoCaja.x / r.width, slot.tamanoCaja.y / r.height) * multiplicador;
            slot.imagen.rectTransform.sizeDelta = new Vector2(r.width * escala, r.height * escala);
        }

        IEnumerator Fade(EstadoSlot slot, float desde, float hasta, bool entrando)
        {
            var rt = slot.imagen.rectTransform;
            float t = 0f;
            float duracion = Mathf.Max(0.01f, duracionFade * Mathf.Abs(hasta - desde));
            while (t < duracion)
            {
                // unscaled para que funcione aunque el menú de pausa ponga timeScale en 0
                t += Time.unscaledDeltaTime;
                float k = Mathf.SmoothStep(0f, 1f, t / duracion);
                slot.grupo.alpha = Mathf.Lerp(desde, hasta, k);

                float offset = entrando ? (1f - k) : k;
                rt.anchoredPosition = slot.posicionBase + new Vector2(slot.direccionEntrada * deslizamiento * offset, 0f);
                yield return null;
            }
            slot.grupo.alpha = hasta;
            rt.anchoredPosition = slot.posicionBase;
        }
    }
}
