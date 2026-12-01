using UnityEngine;

public class BeatManager : MonoBehaviour
{
    public AudioSource audioSource;
    public CubeManager cubeManager;

    public float bpm = 100f;

    private float intervalo;
    private float tiempo;

    private bool activo = false;

    // 🔥 AGREGA ESTO
    public static bool juegoActivo = true;

    void Start()
    {
        intervalo = 60f / bpm;
        Invoke(nameof(ActivarSistema), 1.5f);

        juegoActivo = true; // 👈 importante al iniciar
    }

    void ActivarSistema()
    {
        activo = true;
    }

    void Update()
    {
        // 🚫 detener todo si el juego terminó
        if (!juegoActivo) return;

        if (!activo) return;
        if (!audioSource.isPlaying) return;

        tiempo += Time.deltaTime;

        if (tiempo >= intervalo)
        {
            cubeManager.ActivarBeat();
            tiempo = 0;
        }
    }

    public void Detener()
    {
        activo = false;
        tiempo = 0f;

        juegoActivo = false; // 👈 marcar juego como terminado

        if (audioSource != null)
            audioSource.Stop();
    }
}