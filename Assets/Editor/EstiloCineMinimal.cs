using System.Collections.Generic;
using System.Linq;
using SimpleTwineDialogue;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Menú: Novela Visual > Aplicar estilo Cine Minimal a esta escena
///
/// Acomoda la escena abierta para celular en HORIZONTAL (1920x1080):
/// - Escena del juego (la que tiene TextAdventure): fondo, personajes, franja de diálogo,
///   opciones, botón y menú de pausa.
/// - Menú principal / Créditos: título arriba y botones en una franja abajo.
///
/// Si no te gusta el resultado, cierra la escena SIN guardar y vuelve a abrirla.
/// </summary>
public static class EstiloCineMinimal
{
    const string CarpetaFondos = "Assets/Sprites/Fondos";
    const string PrefabBoton = "Assets/Prefabs/Button.prefab";
    const string SpriteCandado = "Assets/Sprites/UI/candado.png";
    const string SpriteTarjeta = "Assets/Sprites/UI/boton_decision.png";
    const float AltoFranja = 440f;
    const float MargenSuperior = 36f;
    const float MargenLateral = 130f; // en horizontal el notch queda a los costados

    static readonly Color ColorFranja = new Color(0f, 0f, 0f, 0.78f);
    static readonly Color ColorTexto = new Color(0.95f, 0.95f, 0.95f, 1f);
    static readonly Color ColorTextoSecundario = new Color(0.72f, 0.72f, 0.72f, 1f);
    static readonly Color ColorLinea = new Color(1f, 1f, 1f, 0.28f);

    [MenuItem("Novela Visual/Aplicar estilo Cine Minimal a esta escena")]
    static void Aplicar()
    {
        var canvas = Object.FindFirstObjectByType<Canvas>(FindObjectsInactive.Include);
        if (canvas == null)
        {
            EditorUtility.DisplayDialog("Novela Visual", "No encontré ningún Canvas en esta escena.", "Ok");
            return;
        }

        // Solo horizontal, y gira solo entre las dos posiciones horizontales
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        ConfigurarCanvas(canvas);

        var cam = Camera.main;
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
        }

        var textAdventure = Object.FindFirstObjectByType<TextAdventure>(FindObjectsInactive.Include);
        if (textAdventure != null) EstilizarJuego(canvas, textAdventure);
        else EstilizarMenu(canvas);

        EstilizarPrefabBoton();

        EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);
        Debug.Log("Estilo Cine Minimal aplicado. Revisa la escena y guarda con Ctrl+S.");
    }

    const string CarpetaFuentes = "Assets/Fuentes";

    [MenuItem("Novela Visual/Aplicar fuente IM Fell English a esta escena")]
    static void AplicarFellEnglish()
    {
        var regular = CrearFontAsset(CarpetaFuentes + "/IMFellEnglish-Regular.ttf", CarpetaFuentes + "/IMFellEnglish SDF.asset");
        var italica = CrearFontAsset(CarpetaFuentes + "/IMFellEnglish-Italic.ttf", CarpetaFuentes + "/IMFellEnglish Italic SDF.asset");
        if (regular == null)
        {
            EditorUtility.DisplayDialog("Novela Visual", "No encontré " + CarpetaFuentes + "/IMFellEnglish-Regular.ttf", "Ok");
            return;
        }
        // la cursiva de verdad (en vez de inclinar la normal) para los textos en itálica
        if (italica != null && regular.fontWeightTable != null && regular.fontWeightTable.Length > 4)
        {
            regular.fontWeightTable[4].italicTypeface = italica;
            EditorUtility.SetDirty(regular);
        }
        AplicarFuente(regular);
    }

    // Crea (una sola vez) el Font Asset dinámico de TextMeshPro a partir de un .ttf
    static TMP_FontAsset CrearFontAsset(string rutaTtf, string rutaAsset)
    {
        var existente = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(rutaAsset);
        if (existente != null) return existente;
        var font = AssetDatabase.LoadAssetAtPath<Font>(rutaTtf);
        if (font == null) return null;
        var fa = TMP_FontAsset.CreateFontAsset(font, 90, 9, UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 1024, 1024,
                                               AtlasPopulationMode.Dynamic, true);
        fa.name = System.IO.Path.GetFileNameWithoutExtension(rutaAsset);
        AssetDatabase.CreateAsset(fa, rutaAsset);
        fa.atlasTextures[0].name = fa.name + " Atlas";
        AssetDatabase.AddObjectToAsset(fa.atlasTextures[0], fa);
        fa.material.name = fa.name + " Material";
        AssetDatabase.AddObjectToAsset(fa.material, fa);
        AssetDatabase.SaveAssets();
        AssetDatabase.ImportAsset(rutaAsset);
        return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(rutaAsset);
    }

    [MenuItem("Novela Visual/Usar la fuente seleccionada en toda la escena")]
    static void CambiarFuente()
    {
        var fuente = Selection.activeObject as TMP_FontAsset;
        if (fuente == null)
        {
            EditorUtility.DisplayDialog("Novela Visual",
                "Primero selecciona un Font Asset en la ventana Project (el archivo con ícono de 'F' que crea TextMeshPro) y vuelve a usar este menú.", "Ok");
            return;
        }
        AplicarFuente(fuente);
    }

    static void AplicarFuente(TMP_FontAsset fuente)
    {
        int n = 0;
        foreach (var t in Object.FindObjectsByType<TextMeshProUGUI>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            Undo.RecordObject(t, "Cambiar fuente");
            t.font = fuente;
            EditorUtility.SetDirty(t);
            n++;
        }
        // también el botón de las decisiones (prefab)
        if (AssetDatabase.LoadAssetAtPath<GameObject>(PrefabBoton) != null)
        {
            var raiz = PrefabUtility.LoadPrefabContents(PrefabBoton);
            foreach (var t in raiz.GetComponentsInChildren<TextMeshProUGUI>(true)) { t.font = fuente; n++; }
            PrefabUtility.SaveAsPrefabAsset(raiz, PrefabBoton);
            PrefabUtility.UnloadPrefabContents(raiz);
        }
        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        EditorUtility.DisplayDialog("Novela Visual", "Listo: " + n + " textos ahora usan " + fuente.name + ". Guarda la escena con Ctrl+S.", "Ok");
    }

    [MenuItem("Novela Visual/Borrar finales desbloqueados (para probar)")]
    static void BorrarFinales()
    {
        FinalesData.BorrarTodo();
        EditorUtility.DisplayDialog("Novela Visual", "Listo: todos los finales vuelven a tener candado.", "Ok");
    }

    // ---------------------------------------------------------------- Canvas

    static void ConfigurarCanvas(Canvas canvas)
    {
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler == null) scaler = canvas.gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 1f; // la altura manda; en celulares más anchos sobra a los lados
    }

    // ---------------------------------------------------------------- Escena del juego

    static void EstilizarJuego(Canvas canvas, TextAdventure ta)
    {
        var raiz = canvas.transform;
        var gm = ta.gameObject;

        // 1) Fondos (detrás de todo)
        var fondos = Hijo(raiz, "Fondos");
        Estirar(fondos);
        fondos.SetSiblingIndex(0);
        var fondoA = ImagenFondo(fondos, "FondoA");
        var fondoB = ImagenFondo(fondos, "FondoB");

        var fm = gm.GetComponent<FondosManager>();
        if (fm == null) fm = gm.AddComponent<FondosManager>();
        fm.textAdventure = ta;
        fm.fondoA = fondoA;
        fm.fondoB = fondoB;
        fm.fondos = CargarFondos();
        EditorUtility.SetDirty(fm);

        // 2) Personajes (encima del fondo, detrás de la franja)
        var personajes = Hijo(raiz, "Personajes");
        Estirar(personajes);
        personajes.SetSiblingIndex(1);
        var slotIzq = Slot(personajes, "SlotIzquierda", 0f, 500f);
        var slotDer = Slot(personajes, "SlotDerecha", 1f, -560f);

        var pm = gm.GetComponent<PersonajesManager>();
        if (pm != null)
        {
            pm.slotIzquierda = slotIzq;
            pm.slotDerecha = slotDer;
            // Tamaño y dirección de cada personaje (todos los de la derecha miran hacia Pablo)
            foreach (var p in pm.personajes)
            {
                switch (p.etiqueta)
                {
                    case "pablo": p.escala = 1f; p.voltear = false; break;
                    case "azrael": p.escala = 0.78f; p.voltear = false; break;
                    case "espantapajaros": p.escala = 1.1f; p.voltear = true; break;
                    case "bruja": p.escala = 1f; p.voltear = true; break;
                    case "camarada": p.escala = 1.15f; p.voltear = true; break;
                }
            }
            pm.atenuarIzquierdaConCompania = true;
            pm.escalaSecundario = 0.85f;
            pm.brilloSecundario = 0.7f;
            EditorUtility.SetDirty(pm);
        }

        // 3) Franja de diálogo abajo
        var franja = Hijo(raiz, "CajaDialogo");
        franja.anchorMin = new Vector2(0, 0);
        franja.anchorMax = new Vector2(1, 0);
        franja.pivot = new Vector2(0.5f, 0);
        franja.anchoredPosition = Vector2.zero;
        franja.sizeDelta = new Vector2(0, AltoFranja);
        franja.SetSiblingIndex(2);
        var imgFranja = Comp<Image>(franja.gameObject);
        imgFranja.sprite = null;
        imgFranja.color = ColorFranja;

        // Mover el Scroll View dentro de la franja
        var scroll = ta.passageText.GetComponentInParent<ScrollRect>(true);
        if (scroll != null)
        {
            var srt = (RectTransform)scroll.transform;
            srt.SetParent(franja, false);
            Estirar(srt, MargenLateral, 24, MargenLateral - 40, 30);
            var imgScroll = scroll.GetComponent<Image>();
            if (imgScroll != null) imgScroll.color = new Color(1, 1, 1, 0);

            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
            scroll.verticalScrollbarSpacing = 8;

            if (scroll.viewport != null) Estirar(scroll.viewport, 0, 0, 24, 0);

            if (scroll.verticalScrollbar != null)
            {
                var sb = scroll.verticalScrollbar;
                var sbrt = (RectTransform)sb.transform;
                sbrt.sizeDelta = new Vector2(8, sbrt.sizeDelta.y);
                var sbImg = sb.GetComponent<Image>();
                if (sbImg != null) sbImg.color = new Color(1, 1, 1, 0.06f);
                if (sb.handleRect != null)
                {
                    var hImg = sb.handleRect.GetComponent<Image>();
                    if (hImg != null) hImg.color = new Color(1, 1, 1, 0.35f);
                }
            }

            if (scroll.content != null)
            {
                var content = scroll.content;
                content.anchorMin = new Vector2(0, 1);
                content.anchorMax = new Vector2(1, 1);
                content.pivot = new Vector2(0.5f, 1);
                content.anchoredPosition = Vector2.zero;
                content.sizeDelta = new Vector2(0, content.sizeDelta.y);

                var vlg = Comp<VerticalLayoutGroup>(content.gameObject);
                vlg.padding = new RectOffset(0, 0, 0, 24);
                vlg.spacing = 28;
                vlg.childAlignment = TextAnchor.UpperLeft;
                vlg.childControlWidth = true;
                vlg.childControlHeight = true;
                vlg.childForceExpandWidth = true;
                vlg.childForceExpandHeight = false;

                var csf = Comp<ContentSizeFitter>(content.gameObject);
                csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
                csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            }
        }

        // Texto del passage
        var txt = ta.passageText;
        txt.fontSize = 34;
        txt.enableAutoSizing = false;
        txt.color = ColorTexto;
        txt.alignment = TextAlignmentOptions.TopLeft;
        txt.lineSpacing = 8;
        txt.textWrappingMode = TextWrappingModes.Normal;
        txt.margin = Vector4.zero;

        // Contenedor de opciones
        if (ta.choiceButtonContainer != null)
        {
            var vlg = Comp<VerticalLayoutGroup>(ta.choiceButtonContainer.gameObject);
            vlg.spacing = 14;
            vlg.padding = new RectOffset(180, 180, 8, 8); // botones un poco más angostos que el texto
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
        }

        // 4) Contador de decisiones: pequeño, arriba a la izquierda
        if (ta.myChoiceCounterUI != null)
        {
            var c = ta.myChoiceCounterUI;
            var crt = c.rectTransform;
            crt.SetParent(raiz, false);
            crt.anchorMin = crt.anchorMax = new Vector2(0, 1);
            crt.pivot = new Vector2(0, 1);
            crt.localScale = Vector3.one;
            crt.anchoredPosition = new Vector2(MargenLateral, -MargenSuperior - 20);
            crt.sizeDelta = new Vector2(700, 60);
            c.text = "Decisiones: 0";
            c.fontSize = 26;
            c.enableAutoSizing = false;
            c.color = ColorTextoSecundario;
            c.alignment = TextAlignmentOptions.Left;
            crt.SetSiblingIndex(3);
        }

        // 5) Botón de pausa arriba a la derecha + menú de pausa
        var panel = Buscar(raiz, "PausaPanel");
        foreach (var boton in raiz.GetComponentsInChildren<Button>(true))
        {
            if (Llama(boton, "Resume") && panel != null && boton.transform.parent != panel)
            {
                // "Continuar" pertenece al panel de pausa (se había salido en la versión anterior)
                boton.transform.SetParent(panel, false);
                var tc = boton.GetComponentsInChildren<TextMeshProUGUI>(true).FirstOrDefault(t => t.name != "Flecha");
                if (tc != null && tc.text == "II") tc.text = "Continuar";
                continue;
            }
            if (!Llama(boton, "Pause")) continue;

            var brt = (RectTransform)boton.transform;
            brt.SetParent(raiz, false);
            brt.localScale = Vector3.one;
            brt.anchorMin = brt.anchorMax = new Vector2(1, 1);
            brt.pivot = new Vector2(1, 1);
            brt.anchoredPosition = new Vector2(-MargenLateral + 40, -MargenSuperior);
            brt.sizeDelta = new Vector2(96, 96);
            var img = Comp<Image>(boton.gameObject);
            img.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
            img.type = Image.Type.Simple;
            img.color = new Color(0, 0, 0, 0.55f);
            img.raycastTarget = true;
            boton.targetGraphic = img;
            boton.transition = Selectable.Transition.ColorTint;
            var cols = boton.colors;
            cols.normalColor = Color.white;
            cols.highlightedColor = Color.white;
            cols.pressedColor = new Color(0.6f, 0.6f, 0.6f, 1f);
            cols.selectedColor = Color.white;
            boton.colors = cols;
            foreach (var hijo in boton.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                if (hijo.name == "Flecha") { Object.DestroyImmediate(hijo.gameObject); continue; }
                hijo.text = "II";
                hijo.fontSize = 40;
                hijo.fontStyle = FontStyles.Bold;
                hijo.enableAutoSizing = false;
                hijo.color = Color.white;
                hijo.alignment = TextAlignmentOptions.Center;
                hijo.raycastTarget = false;
                hijo.rectTransform.localScale = Vector3.one;
                Estirar(hijo.rectTransform);
            }
            var lin = boton.transform.Find("Linea");
            if (lin != null) Object.DestroyImmediate(lin.gameObject);
            var le = boton.GetComponent<LayoutElement>();
            if (le != null) Object.DestroyImmediate(le);
            brt.SetAsLastSibling();
        }

        if (panel != null)
        {
            var prt = (RectTransform)panel;
            prt.SetParent(raiz, false);
            Estirar(prt);
            var img = Comp<Image>(panel.gameObject);
            img.sprite = null;
            img.color = new Color(0, 0, 0, 0.8f);
            img.raycastTarget = true; // bloquea clics al juego mientras está en pausa

            // Título y botones del panel en columna centrada
            var botones = panel.GetComponentsInChildren<Button>(true)
                .Where(b => b.transform.parent == panel)
                .OrderByDescending(b => ((RectTransform)b.transform).anchoredPosition.y).ToList();
            var titulo = panel.GetComponentsInChildren<TextMeshProUGUI>(true)
                .FirstOrDefault(x => x.transform.parent == panel);

            if (titulo != null)
            {
                var trt = titulo.rectTransform;
                trt.localScale = Vector3.one;
                trt.anchorMin = trt.anchorMax = new Vector2(0.5f, 0.5f);
                trt.pivot = new Vector2(0.5f, 0.5f);
                trt.anchoredPosition = new Vector2(0, 280);
                trt.sizeDelta = new Vector2(900, 140);
                titulo.fontSize = 72;
                titulo.enableAutoSizing = false;
                titulo.color = ColorTexto;
                titulo.alignment = TextAlignmentOptions.Center;
                titulo.characterSpacing = 8;
            }

            float y = 60;
            foreach (var b in botones)
            {
                var bt = (RectTransform)b.transform;
                bt.localScale = Vector3.one;
                bt.anchorMin = bt.anchorMax = new Vector2(0.5f, 0.5f);
                bt.pivot = new Vector2(0.5f, 0.5f);
                bt.anchoredPosition = new Vector2(0, y);
                bt.sizeDelta = new Vector2(760, 120);
                bt.sizeDelta = new Vector2(620, 110);
                EstilizarFila(b, 42, true, 0.1f, false);
                y -= 136;
            }
            panel.SetAsLastSibling();
        }

        // 6) Pantalla de final (aparece con fundido al llegar a un final)
        CrearPantallaFinal((RectTransform)raiz);

        EditorUtility.SetDirty(canvas);
    }

    static Image ImagenFondo(RectTransform padre, string nombre)
    {
        var rt = Hijo(padre, nombre);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(1920, 1080);
        var img = Comp<Image>(rt.gameObject);
        img.raycastTarget = false;
        img.color = Color.white;
        img.preserveAspect = false;
        var fit = Comp<AspectRatioFitter>(rt.gameObject);
        fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent; // cubre toda la pantalla
        fit.aspectRatio = 1920f / 1080f;
        var cg = Comp<CanvasGroup>(rt.gameObject);
        cg.alpha = nombre == "FondoA" ? 1f : 0f;
        cg.blocksRaycasts = false;
        cg.interactable = false;

        // Para ver algo en el editor, el primer fondo muestra "claro"
        if (nombre == "FondoA")
            img.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(CarpetaFondos + "/claro.png");
        return img;
    }

    static Image Slot(RectTransform padre, string nombre, float anclaX, float x)
    {
        var rt = Hijo(padre, nombre);
        rt.anchorMin = rt.anchorMax = new Vector2(anclaX, 0);
        rt.pivot = new Vector2(0.5f, 0);
        // los pies quedan detrás de la franja, como en una novela visual
        rt.anchoredPosition = new Vector2(x, 40f); // los pies quedan detrás de la franja
        rt.sizeDelta = new Vector2(950, 1030);
        rt.localScale = Vector3.one;
        var img = Comp<Image>(rt.gameObject);
        img.raycastTarget = false;
        img.preserveAspect = false;
        var cg = Comp<CanvasGroup>(rt.gameObject);
        cg.alpha = 0f;
        cg.blocksRaycasts = false;
        cg.interactable = false;
        return img;
    }

    static void Niebla(RectTransform raiz, string nombre, Texture2D tex, int orden, float velocidad, float repeticiones, Color color, float y)
    {
        var rt = Hijo(raiz, nombre);
        rt.anchorMin = new Vector2(0, 0.5f);
        rt.anchorMax = new Vector2(1, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0, y);
        rt.sizeDelta = new Vector2(0, 700);
        rt.localScale = Vector3.one;
        rt.SetSiblingIndex(orden);
        var raw = Comp<RawImage>(rt.gameObject);
        raw.texture = tex;
        raw.color = color;
        raw.raycastTarget = false;
        var nm = Comp<NieblaMovil>(rt.gameObject);
        nm.velocidad = velocidad;
        nm.repeticiones = repeticiones;
    }

    static List<FondosManager.Fondo> CargarFondos()
    {
        var lista = new List<FondosManager.Fondo>();
        foreach (var guid in AssetDatabase.FindAssets("t:Sprite", new[] { CarpetaFondos }))
        {
            var ruta = AssetDatabase.GUIDToAssetPath(guid);
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ruta);
            if (sprite == null) continue;
            lista.Add(new FondosManager.Fondo
            {
                etiqueta = System.IO.Path.GetFileNameWithoutExtension(ruta),
                sprite = sprite
            });
        }
        return lista;
    }

    // ---------------------------------------------------------------- Menú principal / Créditos

    static void EstilizarMenu(Canvas canvas)
    {
        var raiz = (RectTransform)canvas.transform;

        // Guardar el orden visual original (de arriba a abajo) antes de mover nada
        var elementos = new List<RectTransform>();
        var franjaVieja = raiz.Find("Franja");
        if (franjaVieja != null)
        {
            // Ya se aplicó antes: tomar los botones en el orden en que están
            foreach (Transform h in franjaVieja)
                if (h.name != "Titulo" && (h.GetComponent<Button>() != null || h.GetComponent<TextMeshProUGUI>() != null))
                    elementos.Add((RectTransform)h);
        }
        foreach (Transform h in raiz)
        {
            if (h.name == "Fondo" || h.name == "Titulo" || h.name == "Franja" || h.name.StartsWith("Niebla")) continue;
            if (h.GetComponent<Button>() != null || h.GetComponent<TextMeshProUGUI>() != null)
                elementos.Add((RectTransform)h);
        }
        if (franjaVieja == null)
            elementos = elementos.OrderByDescending(e => e.anchoredPosition.y).ToList();

        // Fondo
        var fondo = Hijo(raiz, "Fondo");
        fondo.anchorMin = fondo.anchorMax = new Vector2(0.5f, 0.5f);
        fondo.pivot = new Vector2(0.5f, 0.5f);
        fondo.anchoredPosition = Vector2.zero;
        fondo.sizeDelta = new Vector2(1920, 1080);
        fondo.SetSiblingIndex(0);
        var imgFondo = Comp<Image>(fondo.gameObject);
        imgFondo.raycastTarget = false;
        if (imgFondo.sprite == null)
            imgFondo.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(CarpetaFondos + "/menu.png");
        var fit = Comp<AspectRatioFitter>(fondo.gameObject);
        fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fit.aspectRatio = 1920f / 1080f;

        // Niebla que se mueve (dos capas a distinta velocidad)
        var texNiebla = AssetDatabase.LoadAssetAtPath<Texture2D>(CarpetaFondos + "/niebla.png");
        if (texNiebla != null)
        {
            Niebla(raiz, "NieblaLejos", texNiebla, 1, 0.006f, 1.6f, new Color(1, 1, 1, 0.35f), 20);
            Niebla(raiz, "NieblaCerca", texNiebla, 2, -0.012f, 1.1f, new Color(1, 1, 1, 0.45f), -200);
        }

        // Panel oscuro a la izquierda, de arriba a abajo, con el título y los botones
        var franja = Hijo(raiz, "Franja");
        franja.anchorMin = new Vector2(0, 0);
        franja.anchorMax = new Vector2(0, 1);
        franja.pivot = new Vector2(0, 0.5f);
        franja.anchoredPosition = Vector2.zero;
        franja.sizeDelta = new Vector2(820, 0);
        franja.localScale = Vector3.one;
        var img = Comp<Image>(franja.gameObject);
        img.sprite = null;
        img.color = ColorFranja;
        var vlg = Comp<VerticalLayoutGroup>(franja.gameObject);
        vlg.padding = new RectOffset((int)MargenLateral, 70, 60, 60);
        vlg.spacing = 14;
        vlg.childAlignment = TextAnchor.MiddleCenter;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;
        var csfVieja = franja.GetComponent<ContentSizeFitter>();
        if (csfVieja != null) Object.DestroyImmediate(csfVieja);
        franja.SetAsLastSibling();

        var titulo = Buscar(raiz, "Titulo");
        if (titulo != null)
        {
            var trt = (RectTransform)titulo;
            trt.SetParent(franja, false);
            trt.SetSiblingIndex(0);
            trt.localScale = Vector3.one;
            var t = titulo.GetComponent<TextMeshProUGUI>();
            if (t != null)
            {
                t.fontSize = 76;
                t.enableAutoSizing = false;
                t.color = ColorTexto;
                t.alignment = TextAlignmentOptions.Center;
                t.textWrappingMode = TextWrappingModes.Normal;
                t.lineSpacing = -10;
            }
            var leT = Comp<LayoutElement>(titulo.gameObject);
            leT.minHeight = 200;
            leT.preferredHeight = 240;
        }

        foreach (var e in elementos)
        {
            e.SetParent(franja, false);
            e.localScale = Vector3.one;
            var boton = e.GetComponent<Button>();
            if (boton != null)
            {
                EstilizarFila(boton, 36, true, 0.4f, false);
                boton.GetComponent<LayoutElement>().minHeight = 104;
            }
            else
            {
                var t = e.GetComponent<TextMeshProUGUI>();
                t.fontSize = 32;
                t.enableAutoSizing = false;
                t.color = ColorTextoSecundario;
                t.alignment = TextAlignmentOptions.Center;
                var le = Comp<LayoutElement>(e.gameObject);
                le.minHeight = le.preferredHeight = 64;
            }
        }

        // Botón "Finales" y su pantalla (solo en el menú principal)
        if (canvas.gameObject.scene.name.Contains("Menu"))
        {
            var galeria = CrearGaleria(raiz);
            var botonFinales = franja.Find("BotonFinales");
            if (botonFinales == null)
            {
                // Copiar el estilo de un botón que ya existe y ponerlo después del primero (Jugar)
                var modelo = franja.GetComponentsInChildren<Button>(true).FirstOrDefault();
                if (modelo != null)
                {
                    var copia = Object.Instantiate(modelo.gameObject, franja);
                    copia.name = "BotonFinales";
                    botonFinales = copia.transform;
                    botonFinales.SetSiblingIndex(modelo.transform.GetSiblingIndex() + 1);
                }
            }
            if (botonFinales != null)
            {
                var b = botonFinales.GetComponent<Button>();
                while (b.onClick.GetPersistentEventCount() > 0)
                    UnityEditor.Events.UnityEventTools.RemovePersistentListener(b.onClick, 0);
                UnityEditor.Events.UnityEventTools.AddVoidPersistentListener(b.onClick, galeria.Abrir);
                var t = b.GetComponentInChildren<TextMeshProUGUI>(true);
                if (t != null) t.text = "Finales";
                // quitar scripts de escena copiados del botón modelo
                foreach (var mb in b.GetComponents<MonoBehaviour>())
                    if (mb.GetType().Name == "Scene") Object.DestroyImmediate(mb);
                EstilizarFila(b, 36, true, 0.4f, false);
            }
            galeria.transform.SetAsLastSibling();
        }

        EditorUtility.SetDirty(canvas);
    }

    // ---------------------------------------------------------------- Finales

    static void CrearPantallaFinal(RectTransform raiz)
    {
        var rt = Hijo(raiz, "PantallaFinal");
        Estirar(rt);
        rt.gameObject.SetActive(true); // PantallaFinal se oculta sola al iniciar
        var img = Comp<Image>(rt.gameObject);
        img.sprite = null;
        img.color = new Color(0, 0, 0, 0.93f);
        img.raycastTarget = true;
        var cg = Comp<CanvasGroup>(rt.gameObject);
        cg.alpha = 0f;

        var pf = Comp<PantallaFinal>(rt.gameObject);
        pf.grupo = cg;
        pf.etiqueta = Texto(rt, "Etiqueta", new Vector2(0, 250), new Vector2(1200, 60), 34, ColorTextoSecundario, FontStyles.UpperCase, 16);
        pf.nombre = Texto(rt, "Nombre", new Vector2(0, 150), new Vector2(1500, 130), 80, ColorTexto, FontStyles.Normal, 2);
        pf.descripcion = Texto(rt, "Descripcion", new Vector2(0, 0), new Vector2(1200, 170), 34, ColorTextoSecundario, FontStyles.Italic, 0);
        pf.aviso = Texto(rt, "Aviso", new Vector2(0, -130), new Vector2(1200, 50), 26, new Color(0.85f, 0.8f, 0.65f, 1f), FontStyles.UpperCase, 6);
        pf.botonReiniciar = BotonSuelto(rt, "BotonReiniciar", "Volver a empezar", new Vector2(-300, -280));
        pf.botonMenu = BotonSuelto(rt, "BotonMenu", "Volver al menú", new Vector2(300, -280));
        rt.SetAsLastSibling();
        EditorUtility.SetDirty(pf);
    }

    static GaleriaFinales CrearGaleria(RectTransform raiz)
    {
        var rt = Hijo(raiz, "PanelFinales");
        Estirar(rt);
        rt.gameObject.SetActive(true); // GaleriaFinales se oculta sola al iniciar
        var img = Comp<Image>(rt.gameObject);
        img.sprite = null;
        img.color = new Color(0, 0, 0, 0.9f);
        img.raycastTarget = true;
        var cg = Comp<CanvasGroup>(rt.gameObject);
        cg.alpha = 1f;

        var gal = Comp<GaleriaFinales>(rt.gameObject);
        Texto(rt, "TituloFinales", new Vector2(0, 450), new Vector2(1200, 90), 60, ColorTexto, FontStyles.UpperCase, 18);
        gal.contador = Texto(rt, "Contador", new Vector2(0, 375), new Vector2(1200, 50), 26, ColorTextoSecundario, FontStyles.Normal, 2);
        rt.Find("TituloFinales").GetComponent<TextMeshProUGUI>().text = "Finales";

        // Grilla de tarjetas
        var grilla = Hijo(rt, "Grilla");
        grilla.anchorMin = grilla.anchorMax = new Vector2(0.5f, 0.5f);
        grilla.pivot = new Vector2(0.5f, 0.5f);
        grilla.anchoredPosition = new Vector2(0, 10);
        grilla.sizeDelta = new Vector2(1640, 690);
        var gl = Comp<GridLayoutGroup>(grilla.gameObject);
        gl.cellSize = new Vector2(390, 330);
        gl.spacing = new Vector2(26, 26);
        gl.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        gl.constraintCount = 4;
        gl.childAlignment = TextAnchor.MiddleCenter;
        gal.contenedor = grilla;

        // Tarjeta modelo
        var tarjeta = Hijo(grilla, "TarjetaModelo");
        var timg = Comp<Image>(tarjeta.gameObject);
        timg.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpriteTarjeta);
        timg.type = Image.Type.Sliced;
        timg.color = new Color(1, 1, 1, 0.9f);
        timg.raycastTarget = false;
        Comp<CanvasGroup>(tarjeta.gameObject);
        var et = Texto(tarjeta, "Etiqueta", Vector2.zero, Vector2.zero, 22, ColorTextoSecundario, FontStyles.UpperCase, 10);
        Anclar(et.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -22), 40);
        var cand = Hijo(tarjeta, "Candado");
        cand.anchorMin = cand.anchorMax = new Vector2(0.5f, 0.5f);
        cand.pivot = new Vector2(0.5f, 0.5f);
        cand.anchoredPosition = new Vector2(0, 45);
        cand.sizeDelta = new Vector2(96, 96);
        var cimg = Comp<Image>(cand.gameObject);
        cimg.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpriteCandado);
        cimg.color = new Color(0.85f, 0.85f, 0.85f, 1f);
        cimg.raycastTarget = false;
        var nom = Texto(tarjeta, "Nombre", Vector2.zero, Vector2.zero, 32, ColorTexto, FontStyles.Normal, 1);
        Anclar(nom.rectTransform, new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(0, -30), 90);
        var des = Texto(tarjeta, "Descripcion", Vector2.zero, Vector2.zero, 21, ColorTextoSecundario, FontStyles.Italic, 0);
        Anclar(des.rectTransform, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 22), 100);
        tarjeta.gameObject.SetActive(false);
        gal.tarjetaModelo = tarjeta;

        gal.botonVolver = BotonSuelto(rt, "BotonVolver", "Volver", new Vector2(0, -455));
        EditorUtility.SetDirty(gal);
        return gal;
    }

    // Texto centrado (o con márgenes si se usan anclas estiradas)
    static TextMeshProUGUI Texto(RectTransform padre, string nombre, Vector2 pos, Vector2 tam, float tamFuente, Color color, FontStyles estilo, float espaciado)
    {
        var rt = Hijo(padre, nombre);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = tam;
        rt.localScale = Vector3.one;
        var t = Comp<TextMeshProUGUI>(rt.gameObject);
        if (string.IsNullOrEmpty(t.text)) t.text = nombre;
        t.fontSize = tamFuente;
        t.enableAutoSizing = false;
        t.color = color;
        t.fontStyle = estilo;
        t.characterSpacing = espaciado;
        t.alignment = TextAlignmentOptions.Center;
        t.textWrappingMode = TextWrappingModes.Normal;
        t.raycastTarget = false;
        return t;
    }

    // Ancla un texto a lo ancho de la tarjeta, con margen de 24 a cada lado
    static void Anclar(RectTransform rt, Vector2 min, Vector2 max, Vector2 pos, float alto)
    {
        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.pivot = new Vector2(0.5f, min.y);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(-48, alto);
    }

    static Button BotonSuelto(RectTransform padre, string nombre, string texto, Vector2 pos)
    {
        var rt = Hijo(padre, nombre);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(520, 104);
        Comp<Image>(rt.gameObject);
        var b = Comp<Button>(rt.gameObject);
        var trt = Hijo(rt, "Texto");
        var t = Comp<TextMeshProUGUI>(trt.gameObject);
        t.text = texto;
        EstilizarFila(b, 32, true, 0.6f, true);
        // dentro de pantallas sueltas no hay Layout Group que lo acomode
        var vlg = b.GetComponent<VerticalLayoutGroup>();
        if (vlg != null) vlg.padding = new RectOffset(40, 40, 18, 18);
        return b;
    }

    // ---------------------------------------------------------------- Botones

    /// conBorde = true: recuadro redondeado translúcido (decisiones del juego y pantallas de finales)
    /// conBorde = false: solo texto centrado, sin fondo (menú principal, créditos y pausa)
    /// mayusculas = true para menús y pausa; las opciones de la historia van en texto normal.
    static void EstilizarFila(Button b, float tamTexto, bool mayusculas = true, float retrasoInicial = 0.25f, bool conBorde = true)
    {
        b.transform.localScale = Vector3.one;
        var img = Comp<Image>(b.gameObject);
        if (conBorde)
        {
            img.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpriteTarjeta);
            img.type = Image.Type.Sliced;
            img.color = Color.white;
        }
        else
        {
            img.sprite = null;
            img.color = new Color(1, 1, 1, 0.001f); // invisible pero sigue recibiendo toques
        }
        img.raycastTarget = true;

        // Quitar adornos del estilo anterior (flecha y línea)
        var flecha = b.transform.Find("Flecha");
        if (flecha != null) Object.DestroyImmediate(flecha.gameObject, true);
        var linea = b.transform.Find("Linea");
        if (linea != null) Object.DestroyImmediate(linea.gameObject, true);

        var texto = b.GetComponentInChildren<TextMeshProUGUI>(true);
        if (texto != null)
        {
            Estirar(texto.rectTransform, 24, 0, 24, 0);
            texto.raycastTarget = false;
            texto.fontSize = tamTexto;
            texto.enableAutoSizing = false;
            texto.color = conBorde ? Color.white : new Color(0.9f, 0.9f, 0.9f, 1f);
            texto.alignment = TextAlignmentOptions.Center;
            texto.textWrappingMode = TextWrappingModes.Normal;
            texto.overflowMode = TextOverflowModes.Overflow;
            texto.fontStyle = mayusculas ? FontStyles.UpperCase : FontStyles.Normal;
            texto.characterSpacing = mayusculas ? 14 : 2;
            texto.lineSpacing = 0;
            texto.transform.SetSiblingIndex(0);
        }

        // Al tocar, el recuadro (o el texto, si no tiene recuadro) se apaga suavemente
        b.transition = Selectable.Transition.ColorTint;
        b.targetGraphic = conBorde || texto == null ? (Graphic)img : texto;
        var cols = b.colors;
        cols.normalColor = Color.white;
        cols.highlightedColor = Color.white;
        cols.selectedColor = Color.white;
        cols.pressedColor = conBorde ? new Color(0.55f, 0.55f, 0.55f, 1f) : new Color(0.45f, 0.45f, 0.45f, 1f);
        cols.colorMultiplier = 1f;
        cols.fadeDuration = 0.15f;
        b.colors = cols;

        var le = Comp<LayoutElement>(b.gameObject);
        le.minHeight = conBorde ? 84 : 100;
        le.preferredHeight = -1;

        // El botón crece con su texto (las opciones largas pueden ocupar dos líneas)
        var vlg = Comp<VerticalLayoutGroup>(b.gameObject);
        vlg.padding = conBorde ? new RectOffset(40, 40, 18, 18) : new RectOffset(24, 24, 22, 22);
        vlg.childAlignment = TextAnchor.MiddleCenter;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        // Aparecer con fade
        Comp<CanvasGroup>(b.gameObject);
        var ap = Comp<BotonAparicion>(b.gameObject);
        ap.retrasoInicial = retrasoInicial;

        EditorUtility.SetDirty(b.gameObject);
    }

    static void EstilizarPrefabBoton()
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(PrefabBoton) == null) return;
        var raiz = PrefabUtility.LoadPrefabContents(PrefabBoton);
        try
        {
            var b = raiz.GetComponent<Button>();
            if (b != null)
            {
                ((RectTransform)b.transform).sizeDelta = new Vector2(1200, 90);
                // Decisiones: con recuadro, así no se confunden con el texto
                EstilizarFila(b, 32, false, 0.35f, true);
                PrefabUtility.SaveAsPrefabAsset(raiz, PrefabBoton);
            }
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(raiz);
        }
    }

    // ---------------------------------------------------------------- Utilidades

    static T Comp<T>(GameObject go) where T : Component
    {
        var c = go.GetComponent<T>();
        return c != null ? c : go.AddComponent<T>();
    }

    static RectTransform Hijo(Transform padre, string nombre)
    {
        var existente = padre.Find(nombre);
        if (existente != null) return (RectTransform)existente;
        var go = new GameObject(nombre, typeof(RectTransform));
        go.layer = 5; // UI
        var rt = (RectTransform)go.transform;
        rt.SetParent(padre, false);
        return rt;
    }

    // ¿El botón llama a este método en su OnClick (configurado en el Inspector)?
    static bool Llama(Button b, string metodo)
    {
        for (int i = 0; i < b.onClick.GetPersistentEventCount(); i++)
            if (b.onClick.GetPersistentMethodName(i) == metodo) return true;
        return false;
    }

    static Transform Buscar(Transform raiz, string nombre)
    {
        foreach (var t in raiz.GetComponentsInChildren<Transform>(true))
            if (t.name == nombre) return t;
        return null;
    }

    static void Estirar(RectTransform rt, float izq = 0, float abajo = 0, float der = 0, float arriba = 0)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = new Vector2(izq, abajo);
        rt.offsetMax = new Vector2(-der, -arriba);
        rt.localScale = Vector3.one;
    }
}
