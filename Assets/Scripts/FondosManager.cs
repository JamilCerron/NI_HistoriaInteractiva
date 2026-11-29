using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SimpleTwineDialogue
{
    /// <summary>
    /// Cambia el fondo según la etiqueta "fondo-xxx" del passage, con un fundido cruzado.
    ///
    ///   :: Charla [pablo azrael fondo-vacio-blanco] {...}
    ///
    /// Si un passage no tiene etiqueta de fondo, se queda el fondo anterior.
    /// Para cambiar un fondo provisional: reemplaza el PNG en Assets/Sprites/Fondos
    /// por el tuyo, con el mismo nombre de archivo.
    /// </summary>
    public class FondosManager : MonoBehaviour
    {
        [System.Serializable]
        public class Fondo
        {
            [Tooltip("Nombre sin 'fondo-'. Ej: cueva  →  etiqueta en Twine: fondo-cueva")]
            public string etiqueta;
            public Sprite sprite;
        }

        public TextAdventure textAdventure;
        [Tooltip("Dos imágenes a pantalla completa, una encima de otra (para el fundido)")]
        public Image fondoA;
        public Image fondoB;
        public List<Fondo> fondos = new List<Fondo>();
        public float duracionFade = 0.6f;

        private Image visible, oculta;
        private string actual;
        private Coroutine rutina;

        void Awake()
        {
            if (textAdventure == null) textAdventure = FindFirstObjectByType<TextAdventure>();
            Preparar(fondoA);
            Preparar(fondoB);
            visible = fondoA;
            oculta = fondoB;

            // Avisos para encontrar problemas rápido
            if (fondoA == null || fondoB == null)
                Debug.LogError("FondosManager: faltan las imágenes FondoA/FondoB. Usa el menú Novela Visual > Aplicar estilo.");
            int vacios = 0;
            foreach (var f in fondos) if (f.sprite == null) vacios++;
            if (fondos.Count == 0 || vacios > 0)
                Debug.LogWarning("FondosManager: " + fondos.Count + " fondos en la lista, " + vacios + " sin imagen. " +
                                 "Vuelve a usar Novela Visual > Aplicar estilo en esta escena y guarda.");
        }

        void OnEnable()
        {
            if (textAdventure != null) textAdventure.OnPassageDisplayed += AlMostrarPassage;
        }

        void OnDisable()
        {
            if (textAdventure != null) textAdventure.OnPassageDisplayed -= AlMostrarPassage;
        }

        void Preparar(Image img)
        {
            if (img == null) return;
            img.raycastTarget = false;
            Grupo(img).alpha = 0f;
        }

        CanvasGroup Grupo(Image img)
        {
            var g = img.GetComponent<CanvasGroup>();
            if (g == null) g = img.gameObject.AddComponent<CanvasGroup>();
            return g;
        }

        void AlMostrarPassage(TweeParser.Passage passage)
        {
            if (passage.Tags == null) return;
            foreach (var tag in passage.Tags)
            {
                if (!tag.StartsWith("fondo-", System.StringComparison.OrdinalIgnoreCase)) continue;
                CambiarA(tag.Substring(6));
                return;
            }
        }

        public void CambiarA(string etiqueta)
        {
            if (string.Equals(etiqueta, actual, System.StringComparison.OrdinalIgnoreCase)) return;

            Sprite sprite = null;
            foreach (var f in fondos)
                if (string.Equals(f.etiqueta, etiqueta, System.StringComparison.OrdinalIgnoreCase)) { sprite = f.sprite; break; }

            if (sprite == null)
            {
                Debug.LogWarning("FondosManager: no hay imagen para 'fondo-" + etiqueta + "'. Revisa que exista Assets/Sprites/Fondos/" + etiqueta + ".png");
                return;
            }

            actual = etiqueta;
            if (rutina != null)
            {
                // si estaba en medio de un fundido, lo terminamos de golpe
                StopCoroutine(rutina);
                Grupo(oculta).alpha = 0f;
            }
            rutina = StartCoroutine(Fundido(sprite));
        }

        IEnumerator Fundido(Sprite sprite)
        {
            oculta.sprite = sprite;
            var fitter = oculta.GetComponent<AspectRatioFitter>();
            if (fitter != null) fitter.aspectRatio = sprite.rect.width / sprite.rect.height;
            oculta.transform.SetAsLastSibling();

            var gOculta = Grupo(oculta);
            var gVisible = Grupo(visible);
            float t = 0f;
            while (t < duracionFade)
            {
                t += Time.unscaledDeltaTime;
                gOculta.alpha = Mathf.SmoothStep(0f, 1f, t / duracionFade);
                yield return null;
            }
            gOculta.alpha = 1f;
            gVisible.alpha = 0f;

            var tmp = visible; visible = oculta; oculta = tmp;
            rutina = null;
        }
    }
}
