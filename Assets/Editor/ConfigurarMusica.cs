using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class ConfigurarMusica
{
    const string CarpetaAudio = "Assets/Audio";
    const string CarpetaResources = "Assets/Resources";
    const string RutaPrefab = CarpetaResources + "/MusicaManager.prefab";
    const string CarpetaFondos = "Assets/Sprites/Fondos";
    static readonly string[] NoSonFondos = { "menu", "niebla" };

    [MenuItem("Novela Visual/Configurar música y sonidos")]
    static void Configurar()
    {
        if (!AssetDatabase.IsValidFolder(CarpetaAudio)) AssetDatabase.CreateFolder("Assets", "Audio");
        if (!AssetDatabase.IsValidFolder(CarpetaResources)) AssetDatabase.CreateFolder("Assets", "Resources");

        var audios = new Dictionary<string, AudioClip>();
        foreach (var guid in AssetDatabase.FindAssets("t:AudioClip", new[] { CarpetaAudio }))
        {
            var ruta = AssetDatabase.GUIDToAssetPath(guid);
            audios[Path.GetFileNameWithoutExtension(ruta).ToLowerInvariant()] = AssetDatabase.LoadAssetAtPath<AudioClip>(ruta);
        }

        GameObject raiz;
        bool existe = AssetDatabase.LoadAssetAtPath<GameObject>(RutaPrefab) != null;
        raiz = existe ? PrefabUtility.LoadPrefabContents(RutaPrefab) : new GameObject("MusicaManager");
        try
        {
            var mm = raiz.GetComponent<MusicaManager>();
            if (mm == null) mm = raiz.AddComponent<MusicaManager>();

            if (mm.musicaMenu == null && audios.TryGetValue("menu", out var clipMenu)) mm.musicaMenu = clipMenu;

            foreach (var guid in AssetDatabase.FindAssets("t:Sprite", new[] { CarpetaFondos }))
            {
                var nombre = Path.GetFileNameWithoutExtension(AssetDatabase.GUIDToAssetPath(guid));
                if (NoSonFondos.Contains(nombre.ToLowerInvariant())) continue;
                var fila = mm.sonidosFondo.FirstOrDefault(s => string.Equals(s.etiqueta, nombre, System.StringComparison.OrdinalIgnoreCase));
                if (fila == null)
                {
                    fila = new MusicaManager.SonidoFondo { etiqueta = nombre, volumen = 1f };
                    mm.sonidosFondo.Add(fila);
                }
                if (fila.clip == null && audios.TryGetValue(nombre.ToLowerInvariant(), out var clip)) fila.clip = clip;
            }
            mm.sonidosFondo = mm.sonidosFondo.OrderBy(s => s.etiqueta).ToList();

            PrefabUtility.SaveAsPrefabAsset(raiz, RutaPrefab);

            int conSonido = mm.sonidosFondo.Count(s => s.clip != null);
            var faltan = mm.sonidosFondo.Where(s => s.clip == null).Select(s => s.etiqueta).ToList();
            EditorUtility.DisplayDialog("Novela Visual",
                "Listo: " + RutaPrefab + "\n\n" +
                "Menú / créditos / finales: " + (mm.musicaMenu != null ? mm.musicaMenu.name : "(sin sonido: pon Assets/Audio/menu.mp3)") + "\n" +
                "Fondos con sonido: " + conSonido + " de " + mm.sonidosFondo.Count +
                (faltan.Count > 0 ? "\nSin sonido: " + string.Join(", ", faltan) : "") +
                "\n\nPuedes ajustar volúmenes o arrastrar audios a mano en el prefab.",
                "Ok");
        }
        finally
        {
            if (existe) PrefabUtility.UnloadPrefabContents(raiz);
            else Object.DestroyImmediate(raiz);
        }

        var asset = AssetDatabase.LoadAssetAtPath<GameObject>(RutaPrefab);
        Selection.activeObject = asset;
        EditorGUIUtility.PingObject(asset);
    }
}
