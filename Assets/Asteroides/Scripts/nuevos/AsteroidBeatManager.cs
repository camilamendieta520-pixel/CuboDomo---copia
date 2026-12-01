using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public partial class AsteroidBeatManager : MonoBehaviour
{
    // ============================================================
    // ☄️ ASTEROIDES JUGADOR 1
    // ============================================================

    [Header("🔴 JUGADOR 1 - ROJOS")]
    public GameObject[] asteroidesRojos;

    [Header("🔵 JUGADOR 1 - AZULES")]
    public GameObject[] asteroidesAzules;


    // ============================================================
    // ☄️ ASTEROIDES JUGADOR 2
    // ============================================================

    [Header("🟡 JUGADOR 2 - AMARILLOS")]
    public GameObject[] asteroidesAmarillos;

    [Header("🟣 JUGADOR 2 - MORADOS")]
    public GameObject[] asteroidesMorados;


    // ============================================================
    // 🔊 AUDIO
    // ============================================================

    [Header("🔊 SONIDOS DE ACIERTO")]

    public AudioClip sonidoJugador1;
    public AudioClip sonidoJugador2;

    private AudioSource audioSource;


    // ============================================================
    // ✨ PARTICULAS
    // ============================================================

    [Header("✨ PARTICULAS - EXPLOSIÓN")]

    public GameObject prefabParticulasRojo;
    public GameObject prefabParticulasAzul;
    public GameObject prefabParticulasAmarillo;
    public GameObject prefabParticulasMorado;

    public float tiempoDestruirParticulas = 5f;


    // ============================================================
    // 📊 RESULTADOS
    // ============================================================

    [Header("📊 PANTALLA DE RESULTADOS")]

    public GameObject panelResultados;

    public float duracionJuego = 40f;

    private float tiempoJuego = 0f;
    private bool juegoTerminado = false;
    private bool finalIniciado = false;
    private bool bloquearRegeneracion = false;


    // ============================================================
    // 💥 EXPLOSIÓN NORMAL
    // ============================================================

    [Header("💥 EXPLOSION NORMAL")]

    public float duracionExplosion = 0.35f;
    public float tiempoRegeneracion = 0.02f;
    public float duracionRegeneracion = 0.05f;

    public int cantidadFragmentos = 22;
    public int cantidadFragmentosPequenos = 10;

    public float radioExplosion = 1.15f;
    public float tamañoExplosion = 0.55f;

    public float intensidadExplosion = 8f;
    public float aumentoExplosion = 1.16f;


    // ============================================================
    // 🔥 EXPLOSIÓN FINAL OPTIMIZADA
    // ============================================================

    [Header("🔥 EXPLOSION FINAL OPTIMIZADA")]

    public float duracionExplosionFinal = 1.15f;

    public float tamañoExplosionFinal = 1.8f;

    public float radioExplosionFinal = 2.5f;

    // REDUCIDOS PARA EVITAR LAG
    public int fragmentosFinales = 7;
    public int fragmentosPequenosFinales = 3;
    public int rayosFinales = 5;

    public float intensidadExplosionFinal = 18f;

    public float duracionEsperaResultados = 0.7f;

    // Espaciado entre explosiones finales. 0 = todos los asteroides explotan en el mismo fotograma.
    public float retrasoEntreFinales = 0f;


    // ============================================================
    // 🎬 OPTIMIZACIÓN DEL FINAL
    // ============================================================

    [Header("🎬 FINAL - EXPLOSIÓN PESADA / LIGERA")]

    // Si está activo, solo 1 de cada 2 asteroides genera
    // partículas + fragmentos + rayos. Los demás hacen un FX
    // ligero para mantener la ilusión de que todos explotan.
    public bool usarParticulasSoloEnMitad = true;

    // 2 = aproximadamente la mitad de los asteroides.
    public int explosionPesadaCada = 2;

    // Los asteroides que no tienen explosión pesada hacen
    // flash + onda de choque + desaparición.
    public bool usarFXLigeroEnLosDemas = true;

    // Reduce el costo del anillo sin perder el look.
    public int segmentosAnilloFinal = 24;


    // ============================================================
    // 🚀 OPTIMIZACIÓN V2 - FINAL ULTRA LIGERO
    // ============================================================

    [Header("🚀 FINAL V2 - MÁXIMO RENDIMIENTO")]

    // Una sola explosión WOW global en vez de una por asteroide.
    public bool usarUnaSolaExplosionWOW = true;

    // 0 desactiva partículas individuales durante el final para evitar picos de carga.
    // La explosión WOW global y el pop simultáneo dan el cierre visual.
    public int particulasPesadasCada = 0;

    // Los asteroides simplemente hacen un "pop" de escala y desaparecen.
    // Esto reemplaza fragmentos, rayos y anillos individuales.
    public float factorPopFinal = 1.55f;

    public float duracionPopFinal = 0.22f;

    // Solo esta cantidad de asteroides tendrá animación de explosión al final.
    // Los demás desaparecen al instante para evitar picos de CPU/GPU.
    [Min(1)] public int maxAsteroidesConPopFinal = 8;

    // Selecciona uno de cada N asteroides para la animación final.
    [Min(1)] public int saltoSeleccionFinal = 3;

    // Pausa mínima antes del panel para que se vea el cierre.
    public float pausaFinalV2 = 0.35f;


    // ============================================================
    // ⭕ ONDA
    // ============================================================

    [Header("⭕ ONDA DE CHOQUE")]

    public bool usarOnda = true;

    public float tamañoAnillo = 1.35f;

    public float duracionAnillo = 0.32f;

    public float grosorAnillo = 0.045f;

    // MENOS PUNTOS = MENOS CPU
    public int segmentosAnillo = 32;


    // ============================================================
    // ⚡ RAYOS
    // ============================================================

    [Header("⚡ RAYOS")]

    public bool usarRayos = true;

    public int cantidadRayos = 10;

    public float longitudRayos = 1.1f;

    public float grosorRayos = 0.035f;


    // ============================================================
    // 🎵 BEAT POR BPM
    // ============================================================

    [Header("🎵 BEAT POR BPM")]

    // El juego genera un beat según el BPM indicado.
    // Ejemplo:
    // 60 BPM  = 1 beat cada 1 segundo
    // 120 BPM = 1 beat cada 0.5 segundos
    // 140 BPM = 1 beat cada 0.428 segundos
    public float bpm = 120f;

    // Permite activar/desactivar la generación automática de beats.
    public bool modoPrueba = true;

    // Si la canción empieza después de un silencio/intro,
    // puedes retrasar el primer beat.
    public float retrasoPrimerBeat = 0f;

    public float duracionBeat = 0.30f;

    [Header("DOMO - COMPENSACIÓN NDI")]
    public bool modoDomoNDI = true;
    [Min(0f)] public float latenciaNDI = 0.25f;
    [Min(0.01f)] public float ventanaAciertoDomo = 0.40f;


    // ============================================================
    // ✨ PULSO
    // ============================================================

    [Header("✨ PULSO")]

    public float aumentoBeat = 1.08f;

    public float intensidadBeat = 50f;

    public float suavidadPulso = 2.2f;


    // ============================================================
    // 🎨 MATERIAL
    // ============================================================

    [Header("🎨 MATERIAL EXPLOSIONES")]

    public Material materialExplosion;


    // ============================================================
    // 🧠 ESTADO ASTEROIDE
    // ============================================================

    private class EstadoAsteroide
    {
        public GameObject objeto;

        public string color;

        public bool activoBeat;
        public double inicioAciertoNDI = double.PositiveInfinity;
        public double finAciertoNDI = double.NegativeInfinity;
        public bool explotando;
        public bool regenerando;

        public Vector3 escalaOriginal;
        public Vector3 posicionOriginal;
        public Quaternion rotacionOriginal;

        public Renderer renderer;
        public Renderer[] renderersCache;
        public Material material;

        public bool particulasFinalIniciadas;

        public Color colorBase;
        public Color emisionOriginal;

        public Coroutine pulsoCoroutine;
    }


    // ============================================================
    // 📦 ESTADOS
    // ============================================================

    private Dictionary<GameObject, EstadoAsteroide> estados =
        new Dictionary<GameObject, EstadoAsteroide>();

    // Cache reutilizable para evitar crear coroutines separadas
    // para cada asteroide durante el final.
    private List<EstadoAsteroide> estadosFinalesCache =
        new List<EstadoAsteroide>(64);


    // ============================================================
    // 🎨 CACHE DE MATERIALES
    // ============================================================

    private Material materialRojo;
    private Material materialAzul;
    private Material materialAmarillo;
    private Material materialMorado;
    private Material materialBlanco;

    private Material materialCacheGeneral;

    // Duración de cada prefab de partículas calculada una sola vez.
    private Dictionary<GameObject, float> duracionParticulasCache =
        new Dictionary<GameObject, float>();


    // ============================================================
    // 🎵 TIEMPO BEAT
    // ============================================================

    private float tiempoBeat;


    // ============================================================
    // START
    // ============================================================

    void Start()
    {
        PrepararMaterialesFX();

        PrepararAsteroides();

        PrepararCacheDuracionParticulas();

        // ========================================================
        // 🎵 PREPARAR BEAT POR BPM
        // ========================================================

        tiempoBeat = Mathf.Max(retrasoPrimerBeat, 0f);

        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.loop = false;

        if (panelResultados != null)
        {
            panelResultados.SetActive(false);
        }

        tiempoJuego = 0f;
        juegoTerminado = false;
        finalIniciado = false;

        Debug.Log("==============================");
        Debug.Log("🎵 ASTEROID BEAT MANAGER");
        Debug.Log("⏱️ DURACIÓN: " + duracionJuego + " SEGUNDOS");
        Debug.Log("==============================");
        Debug.Log("JUGADOR 1:");
        Debug.Log("J = ROJO");
        Debug.Log("K = AZUL");
        Debug.Log("JUGADOR 2:");
        Debug.Log("A = AMARILLO");
        Debug.Log("S = MORADO");
        Debug.Log("==============================");
    }


    // ============================================================
    // UPDATE
    // ============================================================

    void Update()
    {
        if (juegoTerminado)
            return;

        tiempoJuego += Time.deltaTime;

        if (tiempoJuego >= duracionJuego)
        {
            tiempoJuego = duracionJuego;

            if (!finalIniciado)
            {
                StartCoroutine(FinalizarPartida());
            }

            return;
        }

        if (modoPrueba)
        {
            tiempoBeat -= Time.deltaTime;

            if (tiempoBeat <= 0f)
            {
                ActivarBeat();

                // ====================================================
                // 🎵 BPM → INTERVALO ENTRE BEATS
                // ====================================================
                //
                // 60 / BPM = segundos entre beats.
                //
                // 120 BPM → 0.50 s
                // 100 BPM → 0.60 s
                // 140 BPM → 0.428 s
                //
                float intervaloBeat =
                    60f / Mathf.Max(bpm, 1f);

                tiempoBeat = intervaloBeat;
            }
        }
    }


    // ============================================================
    // 🏁 FINALIZAR PARTIDA
    // ============================================================

    // Permite terminar el AsteroidBeatManager si un jugador pierde sus vidas.
    public void FinalizarPorVidas()
    {
        if (juegoTerminado || finalIniciado)
            return;

        StartCoroutine(FinalizarPartida());
    }

    // ============================================================
    // 🔊 SONIDO FINAL
    // ============================================================

    void ReproducirSonidoFinal()
    {
        if (audioSource == null)
            return;

        if (sonidoJugador1 != null)
        {
            audioSource.PlayOneShot(
                sonidoJugador1
            );
        }

        if (sonidoJugador2 != null)
        {
            audioSource.PlayOneShot(
                sonidoJugador2
            );
        }
    }


    // ============================================================
    // 💥 EXPLOSIÓN FINAL
    // ============================================================

    IEnumerator FinalizarPartida()
    {
        if (juegoTerminado || finalIniciado)
            yield break;

        finalIniciado = true;
        juegoTerminado = true;
        bloquearRegeneracion = true;

        Debug.Log("==============================");
        Debug.Log("🔥🔥🔥 FIN DE PARTIDA 🔥🔥🔥");
        Debug.Log("🚀 FINAL V2 - MÁXIMO RENDIMIENTO");
        Debug.Log("==============================");

        // --------------------------------------------------------
        // DETENER BEATS
        // --------------------------------------------------------

        foreach (KeyValuePair<GameObject, EstadoAsteroide> pareja in estados)
        {
            EstadoAsteroide estado = pareja.Value;

            if (estado == null || estado.objeto == null)
                continue;

            if (estado.pulsoCoroutine != null)
            {
                StopCoroutine(estado.pulsoCoroutine);
                estado.pulsoCoroutine = null;
            }

            estado.activoBeat = false;
            estado.explotando = true;

            RestaurarMaterial(estado);
        }

        // --------------------------------------------------------
        // SONIDO FINAL
        // --------------------------------------------------------

        ReproducirSonidoFinal();

        // --------------------------------------------------------
        // UNA SOLA EXPLOSIÓN WOW
        // --------------------------------------------------------

        Vector3 centroFinal = Vector3.zero;
        int cantidadValidos = 0;

        foreach (KeyValuePair<GameObject, EstadoAsteroide> pareja in estados)
        {
            EstadoAsteroide estado = pareja.Value;

            if (estado == null || estado.objeto == null)
                continue;

            centroFinal += Vector3Segura(
                estado.objeto.transform.position,
                estado.posicionOriginal
            );

            cantidadValidos++;
        }

        if (cantidadValidos > 0)
            centroFinal /= cantidadValidos;

        if (usarUnaSolaExplosionWOW)
        {
            CrearExplosionFinalWOW(
                centroFinal,
                Color.white
            );
        }

        // --------------------------------------------------------
        // SOLO ALGUNOS ASTEROIDES HACEN POP; LOS DEMÁS DESAPARECEN
        // --------------------------------------------------------

        estadosFinalesCache.Clear();

        int indiceValido = 0;
        int seleccionados = 0;

        foreach (KeyValuePair<GameObject, EstadoAsteroide> pareja in estados)
        {
            EstadoAsteroide estado = pareja.Value;

            if (estado == null || estado.objeto == null)
                continue;

            bool debeAnimarse =
                seleccionados < Mathf.Max(1, maxAsteroidesConPopFinal) &&
                (indiceValido % Mathf.Max(1, saltoSeleccionFinal) == 0);

            estado.particulasFinalIniciadas = false;

            if (debeAnimarse)
            {
                estadosFinalesCache.Add(estado);
                seleccionados++;
            }
            else
            {
                // Sin explosión individual ni animación de escala.
                // Ocultar directamente evita actualizar todos los asteroides cada frame.
                SetRenderers(estado.objeto, false);
                estado.objeto.transform.localScale = estado.escalaOriginal;
                estado.activoBeat = false;
                estado.explotando = false;
                estado.regenerando = false;
            }

            indiceValido++;
        }

        if (estadosFinalesCache.Count > 0)
        {
            StartCoroutine(
                ExplosionFinalAsteroidesV2(estadosFinalesCache)
            );
        }

        // --------------------------------------------------------
        // ESPERA
        // --------------------------------------------------------

        yield return new WaitForSeconds(
            Mathf.Max(0f, (estadosFinalesCache.Count - 1) * retrasoEntreFinales) +
            duracionPopFinal +
            pausaFinalV2
        );

        if (panelResultados != null)
        {
            panelResultados.SetActive(true);

            Debug.Log(
                "📊 PANEL DE RESULTADOS ACTIVADO"
            );
        }
    }


    // ============================================================
    // 💥 EXPLOSIÓN FINAL V2 - ULTRA LIGERA
    // ============================================================

    IEnumerator ExplosionFinalAsteroidesV2(
        List<EstadoAsteroide> lista)
    {
        if (lista == null || lista.Count == 0)
            yield break;

        float tiempo = 0f;

        float duracionTotal =
            Mathf.Max(
                0.001f,
                ((lista.Count - 1) * retrasoEntreFinales) +
                duracionPopFinal
            );

        while (tiempo < duracionTotal)
        {
            tiempo += Time.deltaTime;

            for (int i = 0; i < lista.Count; i++)
            {
                EstadoAsteroide estado = lista[i];

                if (estado == null || estado.objeto == null)
                    continue;

                float retraso =
                    i * retrasoEntreFinales;

                if (tiempo < retraso)
                    continue;

                GameObject asteroide =
                    estado.objeto;

                if (asteroide == null)
                    continue;

                if (!estado.particulasFinalIniciadas)
                {
                    estado.particulasFinalIniciadas = true;

                    SetRenderers(
                        asteroide,
                        true
                    );

                    if (
                        particulasPesadasCada > 0 &&
                        i % particulasPesadasCada == 0
                    )
                    {
                        InstanciarExplosionParticulas(
                            asteroide.transform.position,
                            RotacionSegura(
                                asteroide.transform.rotation
                            ),
                            ObtenerColor(estado.color),
                            estado.color
                        );
                    }
                }

                float tiempoAsteroide =
                    tiempo - retraso;

                if (tiempoAsteroide >= duracionPopFinal)
                {
                    SetRenderers(
                        asteroide,
                        false
                    );

                    asteroide.transform.localScale =
                        estado.escalaOriginal;

                    estado.activoBeat = false;
                    estado.explotando = false;
                    estado.regenerando = false;

                    continue;
                }

                float t =
                    Mathf.Clamp01(
                        tiempoAsteroide /
                        Mathf.Max(
                            duracionPopFinal,
                            0.001f
                        )
                    );

                float golpe;

                if (t < 0.45f)
                {
                    float tGolpe =
                        Mathf.Clamp01(
                            t / 0.45f
                        );

                    golpe =
                        Mathf.Lerp(
                            1f,
                            factorPopFinal,
                            Mathf.Sin(
                                tGolpe *
                                Mathf.PI *
                                0.5f
                            )
                        );
                }
                else
                {
                    float tDesaparicion =
                        Mathf.Clamp01(
                            (t - 0.45f) /
                            0.55f
                        );

                    golpe =
                        Mathf.Lerp(
                            factorPopFinal,
                            0.01f,
                            tDesaparicion
                        );
                }

                asteroide.transform.localScale =
                    estado.escalaOriginal * golpe;
            }

            yield return null;
        }

        for (int i = 0; i < lista.Count; i++)
        {
            EstadoAsteroide estado = lista[i];

            if (estado == null || estado.objeto == null)
                continue;

            SetRenderers(
                estado.objeto,
                false
            );

            estado.objeto.transform.localScale =
                estado.escalaOriginal;

            estado.activoBeat = false;
            estado.explotando = false;
            estado.regenerando = false;
        }
    }


    // ============================================================
    // 🎵 ACTIVAR BEAT
    // ============================================================

    public void ActivarBeat()
    {
        if (juegoTerminado)
            return;

        int color1 =
            Random.Range(0, 2);

        if (color1 == 0)
        {
            ActivarAsteroide(
                asteroidesRojos,
                "rojo",
                1
            );
        }
        else
        {
            ActivarAsteroide(
                asteroidesAzules,
                "azul",
                1
            );
        }

        int color2 =
            Random.Range(0, 2);

        if (color2 == 0)
        {
            ActivarAsteroide(
                asteroidesAmarillos,
                "amarillo",
                2
            );
        }
        else
        {
            ActivarAsteroide(
                asteroidesMorados,
                "morado",
                2
            );
        }
    }


    // ============================================================
    // 🎵 ACTIVAR ASTEROIDE
    // ============================================================

    void ActivarAsteroide(
        GameObject[] lista,
        string color,
        int jugador)
    {
        if (
            lista == null ||
            lista.Length == 0
        )
        {
            return;
        }

        GameObject elegido =
            BuscarAsteroideDisponible(
                lista
            );

        if (elegido == null)
            return;

        EstadoAsteroide estado =
            estados[elegido];

        estado.activoBeat = true;
        double ahora = Time.realtimeSinceStartupAsDouble;
        estado.inicioAciertoNDI = ahora + Mathf.Max(0f, latenciaNDI);
        estado.finAciertoNDI = estado.inicioAciertoNDI + Mathf.Max(0.01f, ventanaAciertoDomo);
        estado.explotando = false;
        estado.regenerando = false;

        estado.escalaOriginal =
            EscalaSegura(
                elegido.transform.localScale
            );

        estado.posicionOriginal =
            Vector3Segura(
                elegido.transform.position,
                estado.posicionOriginal
            );

        estado.rotacionOriginal =
            RotacionSegura(
                elegido.transform.rotation
            );

        if (estado.pulsoCoroutine != null)
        {
            StopCoroutine(
                estado.pulsoCoroutine
            );
        }

        estado.pulsoCoroutine =
            StartCoroutine(
                PulsoAsteroide(
                    estado
                )
            );
    }


    // ============================================================
    // 🔎 BUSCAR DISPONIBLE
    // ============================================================

    GameObject BuscarAsteroideDisponible(
        GameObject[] lista)
    {
        foreach (
            GameObject asteroide
            in lista)
        {
            if (asteroide == null)
                continue;

            if (!asteroide.activeInHierarchy)
                continue;

            if (!estados.ContainsKey(asteroide))
                continue;

            EstadoAsteroide estado =
                estados[asteroide];

            if (estado.activoBeat)
                continue;

            // No reutilizar un asteroide mientras su pulso retrasado
            // todavía pueda verse y acertarse en el domo.
            if (modoDomoNDI && Time.realtimeSinceStartupAsDouble <=
                estado.finAciertoNDI + PlayerInput.VentanaAntitrampa + 0.05f)
                continue;

            if (estado.explotando)
                continue;

            if (estado.regenerando)
                continue;

            return asteroide;
        }

        return null;
    }


    // ============================================================
    // ✨ PULSO
    // ============================================================

    IEnumerator PulsoAsteroide(
        EstadoAsteroide estado)
    {
        float tiempo = 0f;

        while (
            tiempo < duracionBeat &&
            estado != null &&
            estado.objeto != null &&
            estado.activoBeat &&
            !estado.explotando
        )
        {
            tiempo += Time.deltaTime;

            float t =
                Mathf.Clamp01(
                    tiempo /
                    Mathf.Max(
                        duracionBeat,
                        0.001f
                    )
                );

            float pulso =
                Mathf.Sin(
                    t * Mathf.PI
                );

            pulso =
                Mathf.Pow(
                    Mathf.Clamp01(pulso),
                    suavidadPulso
                );

            float escala =
                Mathf.Lerp(
                    1f,
                    aumentoBeat,
                    pulso
                );

            Vector3 nuevaEscala =
                estado.escalaOriginal *
                escala;

            if (Vector3Valido(nuevaEscala))
            {
                estado.objeto.transform.localScale =
                    nuevaEscala;
            }

            // Emisión solo durante el pulso. Se conserva el valor máximo
            // que aplicaba el segundo bloque del código original (3.5).
            if (estado.renderersCache != null)
{
    float intensidad = Mathf.Lerp(1f, 3.5f, pulso);
    Color glow = estado.colorBase * intensidad;

    foreach (Renderer r in estado.renderersCache)
    {
        if (r == null) continue;

        foreach (Material mat in r.materials)
        {
            if (mat == null || !mat.HasProperty("_EmissionColor"))
                continue;

            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", glow);
        }
    }
}

            yield return null;
        }

        if (
            estado != null &&
            estado.objeto != null &&
            !estado.explotando
        )
        {
            estado.objeto.transform.localScale =
                estado.escalaOriginal;

            RestaurarMaterial(estado);
        }

        if (estado != null)
        {
            // No descontar vidas automáticamente por cada asteroide que termina su pulso.
            // Con varios asteroides activos, eso podía quitar las 3 vidas en pocos segundos.
            // En Dificil, las vidas se descuentan por una pulsación incorrecta en PlayerInput.

            estado.activoBeat = false;
            estado.pulsoCoroutine = null;
        }
    }


    // ============================================================
    // 🎮 COMPROBAR COLOR
    // ============================================================

    public bool ComprobarColor(
        string colorPresionado,
        int jugador)
    {
        return ComprobarColor(colorPresionado, jugador, Time.realtimeSinceStartupAsDouble);
    }

    // Validar el instante de la pulsación, no el de la confirmación antitrampa.
    public bool ComprobarColor(
        string colorPresionado,
        int jugador,
        double instantePulsacion)
    {
        if (juegoTerminado)
            return false;

        EstadoAsteroide objetivo =
            BuscarBeatActivo(
                colorPresionado,
                jugador,
                instantePulsacion
            );

        if (objetivo == null)
            return false;

        if (jugador == 1)
        {
            SonidoJugador1();
        }
        else
        {
            SonidoJugador2();
        }

        objetivo.activoBeat = false;
        // Consumir el acierto una sola vez, incluso si el botón se repite.
        objetivo.finAciertoNDI = double.NegativeInfinity;
        objetivo.inicioAciertoNDI = double.PositiveInfinity;
        objetivo.explotando = true;

        if (objetivo.pulsoCoroutine != null)
        {
            StopCoroutine(
                objetivo.pulsoCoroutine
            );

            objetivo.pulsoCoroutine = null;
        }

        RestaurarMaterial(
            objetivo
        );

        StartCoroutine(
            ExplotarAsteroide(
                objetivo,
                jugador
            )
        );

        return true;
    }


    // ============================================================
    // 🛡️ COMPATIBILIDAD
    // ============================================================

    public bool ComprobarColor(
        string colorPresionado)
    {
        if (
            colorPresionado == "rojo" ||
            colorPresionado == "azul"
        )
        {
            return ComprobarColor(
                colorPresionado,
                1
            );
        }

        if (
            colorPresionado == "amarillo" ||
            colorPresionado == "morado"
        )
        {
            return ComprobarColor(
                colorPresionado,
                2
            );
        }

        return false;
    }


    // ============================================================
    // 🔎 BUSCAR BEAT ACTIVO
    // ============================================================

    EstadoAsteroide BuscarBeatActivo(
        string color,
        int jugador,
        double? instantePulsacion = null)
    {
        double ahora = instantePulsacion ?? Time.realtimeSinceStartupAsDouble;
        EstadoAsteroide mejor = null;
        // Si hay ventanas superpuestas, resolver primero el pulso más antiguo.
        foreach (
            KeyValuePair<GameObject, EstadoAsteroide> pareja
            in estados)
        {
            EstadoAsteroide estado =
                pareja.Value;

            if (estado == null)
                continue;

            if (estado.objeto == null)
                continue;

            if (modoDomoNDI)
            {
                if (ahora < estado.inicioAciertoNDI || ahora > estado.finAciertoNDI)
                    continue;
            }
            else if (!estado.activoBeat)
                continue;

            if (estado.explotando)
                continue;

            if (estado.regenerando)
                continue;

            if (estado.color != color)
                continue;

            if (jugador == 1)
            {
                if (
                    color != "rojo" &&
                    color != "azul"
                )
                {
                    continue;
                }
            }

            if (jugador == 2)
            {
                if (
                    color != "amarillo" &&
                    color != "morado"
                )
                {
                    continue;
                }
            }

            if (!modoDomoNDI)
                return estado;

            if (mejor == null || estado.inicioAciertoNDI < mejor.inicioAciertoNDI)
                mejor = estado;
        }

        return mejor;
    }


    // ============================================================
    // 🎵 BEAT MUSICA
    // ============================================================

    public void BeatMusica()
    {
        if (!juegoTerminado)
        {
            ActivarBeat();
        }
    }
    
}
