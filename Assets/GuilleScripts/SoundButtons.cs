using UnityEngine;

public class SoundButtons : MonoBehaviour
{
    public AudioClip sonido;
    [Range(0f, 1f)] public float volumen = 1f;

    public void Sonar()
    {
        if (sonido != null)
        {
            AudioSource.PlayClipAtPoint(sonido, Camera.main.transform.position, volumen);
        }
    }
}
