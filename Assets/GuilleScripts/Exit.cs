using UnityEngine;

public class Exit : MonoBehaviour
{
    public void SalirDelJuego()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit(); // Cierra el juego compilado
#endif
    }
}