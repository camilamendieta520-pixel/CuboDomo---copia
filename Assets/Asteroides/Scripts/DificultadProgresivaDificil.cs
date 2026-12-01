using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Solo modifica la dificultad cuando la escena activa se llama exactamente "Dificil".
/// Añade este componente al mismo GameObject que AsteroidBeatManager.
/// </summary>
public class DificultadProgresivaDificil : MonoBehaviour
{
    [Header("REFERENCIA")]
    public AsteroidBeatManager asteroidBeatManager;

    [Header("PROGRESIÓN DE BPM")]
    [Min(1f)] public float bpmInicial = 120f;
    [Min(1f)] public float bpmFinal = 170f;

    [Tooltip("Duración de la progresión en segundos. Idealmente igual a la duración de la partida.")]
    [Min(1f)] public float duracionProgresion = 40f;

    [Tooltip("Mayor que 1 hace que el aumento sea más suave al principio y más fuerte al final.")]
    [Min(0.1f)] public float curvaProgresion = 1.25f;

    [Header("VENTANA DE ACIERTO")]
    [Range(0.3f, 0.9f)]
    [Tooltip("Fracción del intervalo entre beats durante la que el asteroide se puede acertar al final de la progresión.")]
    public float fraccionBeatFinal = 0.65f;

    private float tiempoTranscurrido;
    private float duracionBeatOriginal;
    private bool esNivelDificil;

    private void Awake()
    {
        esNivelDificil =
            SceneManager.GetActiveScene().name == "Dificil";

        if (!esNivelDificil)
        {
            enabled = false;
            return;
        }

        if (asteroidBeatManager == null)
            asteroidBeatManager = GetComponent<AsteroidBeatManager>();

        if (asteroidBeatManager == null)
        {
            Debug.LogError(
                "DificultadProgresivaDificil necesita un AsteroidBeatManager en el mismo GameObject."
            );
            enabled = false;
            return;
        }

        duracionBeatOriginal = asteroidBeatManager.duracionBeat;
        asteroidBeatManager.bpm = bpmInicial;
    }

    private void Update()
    {
        if (!esNivelDificil || asteroidBeatManager == null)
            return;

        tiempoTranscurrido += Time.deltaTime;

        float progreso = Mathf.Clamp01(
            tiempoTranscurrido / Mathf.Max(1f, duracionProgresion)
        );

        // Curva suave: la dificultad aumenta gradualmente y aprieta más al final.
        float progresoCurvado = Mathf.Pow(progreso, Mathf.Max(0.1f, curvaProgresion));

        asteroidBeatManager.bpm = Mathf.Lerp(
            bpmInicial,
            bpmFinal,
            progresoCurvado
        );

        float intervaloBeat = 60f / Mathf.Max(1f, asteroidBeatManager.bpm);
        float ventanaFinal = intervaloBeat * fraccionBeatFinal;

        asteroidBeatManager.duracionBeat = Mathf.Lerp(
            duracionBeatOriginal,
            Mathf.Min(duracionBeatOriginal, ventanaFinal),
            progresoCurvado
        );
    }
}
