using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public void ReiniciarJuego()
    {
        // 🔄 Reactivar tiempo (muy importante)
        Time.timeScale = 1f;

        // 🔄 Reactivar el juego
        BeatManager.juegoActivo = true;

        // 🔄 Recargar la escena actual desde 0
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}