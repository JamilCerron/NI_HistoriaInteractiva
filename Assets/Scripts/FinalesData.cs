using UnityEngine;

/// <summary>
/// Lista de todos los finales de la historia y cuáles ya se desbloquearon.
/// Se guardan en el celular con PlayerPrefs (no se borran al cerrar el juego).
/// Si agregan un final nuevo en Twine, súmenlo aquí con el mismo título de passage.
/// </summary>
public static class FinalesData
{
    public class Final
    {
        public readonly string passage;     // título exacto del passage en Twine
        public readonly string etiqueta;    // "Final 1", "Final verdadero"...
        public readonly string nombre;
        public readonly string descripcion;
        public Final(string passage, string etiqueta, string nombre, string descripcion)
        {
            this.passage = passage; this.etiqueta = etiqueta; this.nombre = nombre; this.descripcion = descripcion;
        }
    }

    public static readonly Final[] Todos =
    {
            new Final("Final: Prisión de Silencio", "Final 1", "Prisión de Silencio", "Huiste de toda decisión hasta quedar atrapado fuera del tiempo."),
            new Final("Final: Sombra sin Pasado", "Final 2", "Sombra sin Pasado", "Borraste tu dolor a cambio de olvidar quién eras."),
            new Final("Final: Cascarón Vacío", "Final 3", "Cascarón Vacío", "Dejaste tu destino al azar y perdiste lo último que te mantenía humano."),
            new Final("Final: El Huésped de la Bruja", "Final 4", "El Huésped de la Bruja", "Preferiste la anestesia eterna antes que la herida de la realidad."),
            new Final("Final: Asfixia en la Niebla", "Final 5", "Asfixia en la Niebla", "Corriste hasta quedarte sin aliento en lugar de enfrentar a tus fantasmas."),
            new Final("Final: Deserción Eterna", "Final 6", "Deserción Eterna", "Quedaste atrapado para siempre en el segundo exacto de tu mayor remordimiento."),
            new Final("Final: El Sueño Dorado", "Final 7", "El Sueño Dorado", "Encontraste la verdad, pero elegiste la mentira en el último umbral."),
            new Final("Regreso con el Elixir", "Final verdadero", "Regreso con el Elixir", "Ahora llevas contigo el verdadero elixir: la sobriedad, la lucidez para enfrentar el dolor y la determinación de reconstruir tu vida sin huir de tus fantasmas."),
    };

    public static Final Buscar(string passage)
    {
        foreach (var f in Todos) if (f.passage == passage) return f;
        return null;
    }

    static string Clave(Final f) => "final_desbloqueado_" + f.passage;

    public static bool EstaDesbloqueado(Final f) => PlayerPrefs.GetInt(Clave(f), 0) == 1;

    /// Devuelve true si es la primera vez que se consigue este final
    public static bool Desbloquear(Final f)
    {
        if (EstaDesbloqueado(f)) return false;
        PlayerPrefs.SetInt(Clave(f), 1);
        PlayerPrefs.Save();
        return true;
    }

    public static int CantidadDesbloqueados()
    {
        int n = 0;
        foreach (var f in Todos) if (EstaDesbloqueado(f)) n++;
        return n;
    }

    /// Para pruebas: borra todos los finales desbloqueados
    public static void BorrarTodo()
    {
        foreach (var f in Todos) PlayerPrefs.DeleteKey(Clave(f));
        PlayerPrefs.Save();
    }
}
