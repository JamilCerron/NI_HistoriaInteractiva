using UnityEngine;

public static class FinalesData
{
    public class Final
    {
        public readonly string passage;
        public readonly string etiqueta;
        public readonly string nombre;
        public readonly string descripcion;
        public Final(string passage, string etiqueta, string nombre, string descripcion)
        {
            this.passage = passage; this.etiqueta = etiqueta; this.nombre = nombre; this.descripcion = descripcion;
        }
    }

    public static readonly Final[] Todos =
    {
            new Final("Final: Prisión de Silencio", "Final", "Prisión de Silencio", "Huiste de toda decisión hasta quedar atrapado fuera del tiempo."),
            new Final("Final: Sombra sin Pasado", "Final", "Sombra sin Pasado", "Borraste tu dolor a cambio de olvidar quién eras."),
            new Final("Final: Cascarón Vacío", "Final", "Cascarón Vacío", "Dejaste tu destino al azar y perdiste lo último que te mantenía humano."),
            new Final("Final: El Huésped de la Bruja", "Final", "El Huésped de la Bruja", "Preferiste la anestesia eterna antes que la herida de la realidad."),
            new Final("Final: Asfixia en la Niebla", "Final", "Asfixia en la Niebla", "Corriste hasta quedarte sin aliento en lugar de enfrentar a tus fantasmas."),
            new Final("Final: Deserción Eterna", "Final", "Deserción Eterna", "Quedaste atrapado para siempre en el segundo exacto de tu mayor remordimiento."),
            new Final("Final: El Sueño Dorado", "Final", "El Sueño Dorado", "Encontraste la verdad, pero elegiste la mentira en el último umbral."),
            new Final("Regreso con el Elixir", "Final", "Regreso con el Elixir", "Ahora llevas contigo el verdadero elixir: la sobriedad, la lucidez para enfrentar el dolor y la determinación de reconstruir tu vida sin huir de tus fantasmas."),
    };

    public static Final Buscar(string passage)
    {
        foreach (var f in Todos) if (f.passage == passage) return f;
        return null;
    }

    static string Clave(Final f) => "final_desbloqueado_" + f.passage;

    public static bool EstaDesbloqueado(Final f) => PlayerPrefs.GetInt(Clave(f), 0) == 1;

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

    public static void BorrarTodo()
    {
        foreach (var f in Todos) PlayerPrefs.DeleteKey(Clave(f));
        PlayerPrefs.Save();
    }
}
