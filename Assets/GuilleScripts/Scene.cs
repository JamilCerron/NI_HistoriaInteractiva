using System;
using UnityEngine;
using UnityEngine.SceneManagement;
public class Scene : MonoBehaviour
{
    [SerializeField] private string sceneName;
    public void CambiarEscena(string nombreEscena)
    {
        TransicionEscena.Cargar(sceneName);
        Time.timeScale = 1;
    }
}