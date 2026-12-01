using UnityEngine;

/// <summary>
/// Controla un prefab de Particle System para crear una neblina
/// que nace en el borde del domo y avanza hacia el centro.
///
/// No necesita Terrain.
/// No necesita RenderGraph.
/// El prefab se arrastra directamente desde el Inspector.
/// </summary>
public class FogDomoController : MonoBehaviour
{
    [Header("PREFAB DE NIEBLA")]
    [Tooltip("Arrastra aquí el prefab Whitish Fog.")]
    public GameObject fogPrefab;

    [Tooltip("Centro de la zona donde están los asteroides.")]
    public Transform centroFog;

    [Header("INICIO")]
    [Tooltip("Tiempo antes de que comience la niebla.")]
    public float tiempoEspera = 3f;

    [Tooltip("Radio inicial desde donde nace la niebla.")]
    public float radioInicial = 45f;

    [Header("MOVIMIENTO")]
    [Tooltip("Velocidad con la que la niebla entra hacia el centro.")]
    public float velocidadEntrada = 2f;

    [Header("PARTÍCULAS")]
    [Tooltip("Cantidad máxima de partículas.")]
    public int maxParticulas = 150;

    [Tooltip("Cantidad de partículas emitidas por segundo.")]
    public float particulasPorSegundo = 10f;

    [Tooltip("Tiempo que vive cada nube.")]
    public float vidaParticula = 18f;

    [Tooltip("Tamaño mínimo de las nubes.")]
    public float tamanoMinimo = 15f;

    [Tooltip("Tamaño máximo de las nubes.")]
    public float tamanoMaximo = 30f;

    [Header("DIFICULTAD")]
    [Tooltip("Si está activo, la niebla aumenta progresivamente.")]
    public bool aumentarDificultad = true;

    [Tooltip("Tiempo que tarda en llegar a la máxima dificultad.")]
    public float tiempoDificultad = 40f;

    [Tooltip("Velocidad máxima de entrada.")]
    public float velocidadMaxima = 5f;

    [Tooltip("Partículas por segundo al máximo.")]
    public float particulasMaximas = 25f;

    [Header("CONTROL")]
    [Tooltip("Limpiar las partículas cuando termina.")]
    public bool limpiarAlFinal = false;

    private GameObject fogInstancia;
    private ParticleSystem fogParticle;

    private ParticleSystem.MainModule main;
    private ParticleSystem.EmissionModule emission;
    private ParticleSystem.ShapeModule shape;
    private ParticleSystem.VelocityOverLifetimeModule velocity;

    private float tiempo;
    private bool iniciado = false;

    private void Start()
    {
        CrearFog();
    }

    private void Update()
    {
        if (!iniciado)
            return;

        tiempo += Time.deltaTime;

        if (tiempo < tiempoEspera)
            return;

        float tiempoActivo = tiempo - tiempoEspera;

        float dificultad = 0f;

        if (aumentarDificultad)
        {
            dificultad = Mathf.Clamp01(
                tiempoActivo / tiempoDificultad
            );
        }
        else
        {
            dificultad = 0f;
        }

        ActualizarFog(dificultad);
    }

    // =========================================================
    // CREAR FOG
    // =========================================================

    private void CrearFog()
    {
        if (fogPrefab == null)
        {
            Debug.LogError(
                "[FogDomoController] No has asignado el prefab de niebla."
            );

            return;
        }

        Vector3 posicion = Vector3.zero;

        if (centroFog != null)
        {
            posicion = centroFog.position;
        }

        fogInstancia = Instantiate(
            fogPrefab,
            posicion,
            Quaternion.identity
        );

        fogInstancia.name = "FOG_DOMO_RUNTIME";

        // Buscar ParticleSystem en el prefab.
        fogParticle = fogInstancia.GetComponent<ParticleSystem>();

        // Por si el ParticleSystem está dentro de un hijo.
        if (fogParticle == null)
        {
            fogParticle =
                fogInstancia.GetComponentInChildren<ParticleSystem>();
        }

        if (fogParticle == null)
        {
            Debug.LogError(
                "[FogDomoController] El prefab no tiene ParticleSystem."
            );

            return;
        }

        // Obtener módulos.
        main = fogParticle.main;
        emission = fogParticle.emission;
        shape = fogParticle.shape;
        velocity = fogParticle.velocityOverLifetime;

        ConfigurarFog();

        fogParticle.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        iniciado = true;
    }

    // =========================================================
    // CONFIGURAR
    // =========================================================

    private void ConfigurarFog()
    {
        // -----------------------------------------------------
        // MAIN
        // -----------------------------------------------------

        main.loop = true;
        main.playOnAwake = false;

        main.startLifetime =
            new ParticleSystem.MinMaxCurve(
                vidaParticula * 0.75f,
                vidaParticula
            );

        main.startSpeed = 0f;

        main.startSize =
            new ParticleSystem.MinMaxCurve(
                tamanoMinimo,
                tamanoMaximo
            );

        main.maxParticles = maxParticulas;

        // -----------------------------------------------------
        // EMISSION
        // -----------------------------------------------------

        emission.enabled = true;

        emission.rateOverTime =
            particulasPorSegundo;

        // -----------------------------------------------------
        // SHAPE
        // -----------------------------------------------------

        shape.enabled = true;

        shape.shapeType =
            ParticleSystemShapeType.Sphere;

        // Las partículas aparecen en el borde.
        shape.radius = radioInicial;

        // MUY IMPORTANTE:
        // 0 = solamente superficie.
        shape.radiusThickness = 0f;

        // -----------------------------------------------------
        // VELOCIDAD RADIAL
        // -----------------------------------------------------

        velocity.enabled = true;

        velocity.space =
            ParticleSystemSimulationSpace.Local;

        // Negativo = hacia el centro.
        velocity.radial =
            new ParticleSystem.MinMaxCurve(
                -velocidadEntrada
            );

        fogParticle.Clear();
        fogParticle.Play();
    }

    // =========================================================
    // ACTUALIZAR DIFICULTAD
    // =========================================================

    private void ActualizarFog(float dificultad)
    {
        // -----------------------------------------------------
        // VELOCIDAD
        // -----------------------------------------------------

        float velocidad =
            Mathf.Lerp(
                velocidadEntrada,
                velocidadMaxima,
                dificultad
            );

        velocity.radial =
            new ParticleSystem.MinMaxCurve(
                -velocidad
            );

        // -----------------------------------------------------
        // CANTIDAD
        // -----------------------------------------------------

        float cantidad =
            Mathf.Lerp(
                particulasPorSegundo,
                particulasMaximas,
                dificultad
            );

        emission.rateOverTime = cantidad;

        // -----------------------------------------------------
        // RADIO
        // -----------------------------------------------------

        // La nube empieza en el borde.
        // A medida que pasa el tiempo la zona de niebla
        // se vuelve más invasiva.

        float radio =
            Mathf.Lerp(
                radioInicial,
                radioInicial * 0.65f,
                dificultad
            );

        shape.radius = radio;
    }

    // =========================================================
    // INICIAR MANUALMENTE
    // =========================================================

    public void IniciarFog()
    {
        if (fogParticle == null)
            return;

        tiempo = tiempoEspera;

        fogParticle.Clear();
        fogParticle.Play();

        iniciado = true;
    }

    // =========================================================
    // DETENER
    // =========================================================

    public void DetenerFog()
    {
        if (fogParticle == null)
            return;

        fogParticle.Stop(
            true,
            ParticleSystemStopBehavior.StopEmitting
        );
    }

    // =========================================================
    // LIMPIAR
    // =========================================================

    public void LimpiarFog()
    {
        if (fogParticle == null)
            return;

        fogParticle.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );
    }

    // =========================================================
    // CONTROL MANUAL
    // =========================================================

    /// <summary>
    /// 0 = niebla mínima.
    /// 1 = niebla máxima.
    /// </summary>
    public void SetDificultad(float valor)
    {
        valor = Mathf.Clamp01(valor);

        float velocidad =
            Mathf.Lerp(
                velocidadEntrada,
                velocidadMaxima,
                valor
            );

        float cantidad =
            Mathf.Lerp(
                particulasPorSegundo,
                particulasMaximas,
                valor
            );

        velocity.radial =
            new ParticleSystem.MinMaxCurve(
                -velocidad
            );

        emission.rateOverTime =
            cantidad;
    }
}