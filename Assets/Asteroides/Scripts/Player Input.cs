using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerInput : MonoBehaviour
{
    [Header("ASTEROID BEAT")]
    public AsteroidBeatManager asteroidBeatManager;

    [Header("CONTROLES ARCADE")]
    [Tooltip("Permite seguir utilizando J, K, A y S como controles.")]
    [SerializeField] private bool usarTeclado = true;
    [Tooltip("Recibe los cuatro botones de colores desde Arduino.")]
    [SerializeField] private bool usarControlesArcade = true;

    private ArcadeSerialInput arcadeInput;
    private bool arcadeEventsSubscribed;

    // Cada jugador tiene dos botones: bit 1 y bit 2.
    // Esperar brevemente para detectar los dos botones aunque el puerto serie
    // entregue cada pulsación en un frame diferente.
    public const float VentanaAntitrampa = 0.06f;
    private sealed class ControlJugador
    {
        public int arcade;
        public int teclado;
        public int pendientes;
        public double instantePulsacion;
        public bool bloqueado;
    }

    private readonly ControlJugador controlJ1 = new ControlJugador();
    private readonly ControlJugador controlJ2 = new ControlJugador();


    [Header("PUNTUACIÓN")]
    public int puntosJ1 = 0;
    public int puntosJ2 = 0;
    public int puntosPorAcierto = 5;


    [Header("TEXTOS PUNTUACIÓN")]
    public TextMeshPro textoJ1_1;
    public TextMeshPro textoJ1_2;
    public TextMeshPro textoJ2_1;
    public TextMeshPro textoJ2_2;


    [Header("TEMPORIZADOR")]
    public TextMeshPro textoTimerJ1;
    public TextMeshPro textoTimerJ2;
    public float tiempoJuego = 40f;


    private float tiempoRestante;
    private float tiempoParpadeo = 0f;
    private bool juegoActivo = true;

    // =========================================================
    // VIDAS: SOLO SE UTILIZAN EN LA ESCENA Dificil
    // =========================================================

    [Header("VIDAS - SOLO DIFICIL")]
    [Min(1)] public int vidasIniciales = 3;
    public TextMeshPro textoVidasJ1_1;
    public TextMeshPro textoVidasJ1_2;
    public TextMeshPro textoVidasJ2_1;
    public TextMeshPro textoVidasJ2_2;

    [Header("EFECTO AL PERDER VIDA")]
    [Tooltip("Sonido corto cuando desaparece una O.")]
    public AudioClip sonidoPerderVida;
    [Tooltip("AudioSource opcional. Si queda vacío, se buscará uno en este objeto.")]
    public AudioSource audioVidas;
    public Color colorDestelloJ1 = new Color(0f, 0.95f, 1f, 1f);
    public Color colorDestelloJ2 = new Color(1f, 0.15f, 0.85f, 1f);
    [Min(0.05f)] public float duracionDestello = 0.22f;
    [Min(1f)] public float escalaMaximaDestello = 1.18f;

    private int vidasJ1;
    private int vidasJ2;
    private bool esNivelDificil;
    private bool jugador1Eliminado;
    private bool jugador2Eliminado;


    [Header("PANEL FINAL")]
    public GameObject panelFinal;
    public TextMeshPro textoGanador;
    public TextMeshPro textoPuntajeJ1;
    public TextMeshPro textoPuntajeJ2;


    [Header("GANADOR DOMO 3D")]
    public GameObject ganadorDomo3D;
    public GameObject ganadorDomo3D_2;


    [Header("AUDIO")]
    public AudioSource musica;


    [Header("SIGUIENTE ESCENA")]
    public string nombreSiguienteEscena = "EscenaFinal";
    public float tiempoAntesDeCambiar = 6f;


    [Header("FADE IN AL ENTRAR")]
    [Tooltip("Duración del Fade In cuando comienza esta escena.")]
    public float duracionFadeIn = 1f;

    private Canvas canvasFadeIn;
    private UnityEngine.UI.Image imagenFadeIn;


    // =========================================================
    // START
    // =========================================================

    private void Start()
    {
        // Reinicia los récords antiguos UNA SOLA VEZ al ejecutar esta versión.
        // Después de este reinicio, los récords se guardan normalmente al
        // finalizar cada partida y no vuelven a borrarse al abrir el juego.
        ReiniciarRecordsAntiguosUnaSolaVez();

        // =====================================================
        // CREAR Y ACTIVAR FADE IN
        // =====================================================

        CrearFadeIn();


        tiempoRestante = tiempoJuego;

        esNivelDificil =
            SceneManager.GetActiveScene().name == "Dificil";

        vidasJ1 = vidasIniciales;
        vidasJ2 = vidasIniciales;

        if (audioVidas == null)
            audioVidas = GetComponent<AudioSource>();

        ActualizarVidas();

        if (panelFinal != null)
        {
            panelFinal.SetActive(false);
        }


        if (ganadorDomo3D != null)
        {
            ganadorDomo3D.SetActive(false);
        }


        if (ganadorDomo3D_2 != null)
        {
            ganadorDomo3D_2.SetActive(false);
        }


        ActualizarPuntos();
        ActualizarTimer();


        // =====================================================
        // INICIAR FADE IN
        // =====================================================

        StartCoroutine(FadeIn());

        // Conectar los eventos del controlador arcade persistente.
        SuscribirControlesArcade();
    }


    // =========================================================
    // CONTROLES ARCADE
    // =========================================================

    private void SuscribirControlesArcade()
    {
        if (!usarControlesArcade || arcadeEventsSubscribed)
            return;

        arcadeInput = ArcadeSerialInput.Instance;

        if (arcadeInput == null)
        {
            Debug.LogWarning(
                "PlayerInput: no se encontró ArcadeSerialInput. " +
                "Comprueba que ArcadeInputManager esté en la escena inicial."
            );
            return;
        }

        arcadeInput.onRedChanged.AddListener(OnRedChanged);
        arcadeInput.onYellowChanged.AddListener(OnYellowChanged);
        arcadeInput.onPurpleChanged.AddListener(OnPurpleChanged);
        arcadeInput.onBlueChanged.AddListener(OnBlueChanged);

        arcadeEventsSubscribed = true;
        Debug.Log("PlayerInput: controles arcade conectados.");
    }

    private void DesuscribirControlesArcade()
    {
        if (!arcadeEventsSubscribed || arcadeInput == null)
            return;

        arcadeInput.onRedChanged.RemoveListener(OnRedChanged);
        arcadeInput.onYellowChanged.RemoveListener(OnYellowChanged);
        arcadeInput.onPurpleChanged.RemoveListener(OnPurpleChanged);
        arcadeInput.onBlueChanged.RemoveListener(OnBlueChanged);

        arcadeEventsSubscribed = false;
    }

    private void OnDisable()
    {
        DesuscribirControlesArcade();
        LimpiarControl(controlJ1);
        LimpiarControl(controlJ2);
    }

    // Los eventos se disparan tanto al presionar como al soltar.
    // Conservamos también las liberaciones para detectar botones simultáneos.
    private void OnRedChanged(bool pressed)
    {
        ActualizarArcade(controlJ1, 1, pressed);
    }

    private void OnYellowChanged(bool pressed)
    {
        ActualizarArcade(controlJ2, 1, pressed);
    }

    private void OnPurpleChanged(bool pressed)
    {
        ActualizarArcade(controlJ2, 2, pressed);
    }

    private void OnBlueChanged(bool pressed)
    {
        ActualizarArcade(controlJ1, 2, pressed);
    }

    private void ActualizarArcade(ControlJugador control, int boton, bool pressed)
    {
        if (!usarControlesArcade || !juegoActivo)
            return;

        int anterior = control.arcade | control.teclado;
        if (pressed)
            control.arcade |= boton;
        else
            control.arcade &= ~boton;

        ProcesarEstado(control, anterior);
    }

    private void ActualizarTeclado(ControlJugador control, KeyCode primero, KeyCode segundo)
    {
        int anterior = control.arcade | control.teclado;
        control.teclado = (Input.GetKey(primero) ? 1 : 0) |
                          (Input.GetKey(segundo) ? 2 : 0);
        ProcesarEstado(control, anterior);
    }

    private void ProcesarEstado(ControlJugador control, int anterior)
    {
        int actual = control.arcade | control.teclado;

        if (actual == 3)
        {
            // Ambos colores presionados: cancelar cualquier intento pendiente.
            if (!control.bloqueado)
                Debug.Log("Antitrampa: ambos botones presionados.");
            control.bloqueado = true;
            control.pendientes = 0;
            return;
        }

        if (control.bloqueado)
        {
            // No se permite acertar soltando solo uno de los botones.
            if (actual == 0)
                control.bloqueado = false;
            return;
        }

        int nuevaPulsacion = actual & ~anterior;
        if (nuevaPulsacion == 0)
            return;

        if (control.pendientes != 0 && control.pendientes != nuevaPulsacion)
        {
            // Dos colores distintos antes de confirmar el primero.
            control.pendientes = 0;
            control.bloqueado = actual != 0;
            Debug.Log("Antitrampa: pulsación doble cancelada.");
            return;
        }

        if (control.pendientes == 0)
        {
            control.pendientes = nuevaPulsacion;
            control.instantePulsacion = Time.realtimeSinceStartupAsDouble;
        }
    }

    private void LateUpdate()
    {
        if (!juegoActivo)
            return;

        ResolverControl(controlJ1, 1, "rojo", "azul");
        if (juegoActivo)
            ResolverControl(controlJ2, 2, "amarillo", "morado");
    }

    private void ResolverControl(ControlJugador control, int jugador, string primero, string segundo)
    {
        if (control.pendientes == 0 ||
            Time.realtimeSinceStartupAsDouble - control.instantePulsacion < VentanaAntitrampa)
            return;

        int intento = control.pendientes;
        double instante = control.instantePulsacion;
        control.pendientes = 0;

        if (control.bloqueado || intento == 3)
            return;

        if (intento == 1)
            Intentar(primero, jugador, instante);
        else if (intento == 2)
            Intentar(segundo, jugador, instante);
    }

    private void LimpiarControl(ControlJugador control)
    {
        control.arcade = 0;
        control.teclado = 0;
        control.pendientes = 0;
        control.bloqueado = false;
    }


    // =========================================================
    // UPDATE
    // =========================================================

    private void Update()
    {
        // REINICIAR RECORDS CON CTRL + SHIFT + R
        // Funciona incluso cuando la partida ya terminó.
        if (Input.GetKey(KeyCode.LeftControl) &&
            Input.GetKey(KeyCode.LeftShift) &&
            Input.GetKeyDown(KeyCode.R))
        {
            ResetearTodosLosRecordsHistoricos();
            Debug.Log("Todos los récords históricos fueron reiniciados.");
        }

        if (!juegoActivo)
            return;


        tiempoRestante -= Time.deltaTime;


        ActualizarTimer();


        // =====================================================
        // EFECTO DE PARPADEO DEL TIMER
        // =====================================================

        if (
            tiempoRestante <= 10f &&
            tiempoRestante > 0f
        )
        {
            tiempoParpadeo += Time.deltaTime;


            float brillo = Mathf.Lerp(
                0.15f,
                1f,
                (Mathf.Sin(tiempoParpadeo * 14f) + 1f) / 2f
            );


            if (textoTimerJ1 != null)
            {
                Color colorJ1 =
                    textoTimerJ1.color;

                colorJ1.a =
                    brillo;

                textoTimerJ1.color =
                    colorJ1;
            }


            if (textoTimerJ2 != null)
            {
                Color colorJ2 =
                    textoTimerJ2.color;

                colorJ2.a =
                    brillo;

                textoTimerJ2.color =
                    colorJ2;
            }
        }
        else
        {
            if (textoTimerJ1 != null)
            {
                Color colorJ1 =
                    textoTimerJ1.color;

                colorJ1.a = 1f;

                textoTimerJ1.color =
                    colorJ1;
            }


            if (textoTimerJ2 != null)
            {
                Color colorJ2 =
                    textoTimerJ2.color;

                colorJ2.a = 1f;

                textoTimerJ2.color =
                    colorJ2;
            }
        }


        // =====================================================
        // FIN DEL TIEMPO
        // =====================================================

        if (tiempoRestante <= 0f)
        {
            tiempoRestante = 0f;

            FinDelJuego();

            return;
        }


        // =====================================================
        // CONTROLES DE TECLADO (OPCIONALES)
        // =====================================================

        if (usarTeclado)
        {
            ActualizarTeclado(controlJ1, KeyCode.J, KeyCode.K);
            ActualizarTeclado(controlJ2, KeyCode.A, KeyCode.S);
        }
    }


    // =========================================================
    // INTENTAR ACIERTO
    // =========================================================

    private void Intentar(
        string color,
        int jugador,
        double instantePulsacion
    )
    {
        if (asteroidBeatManager == null)
        {
            Debug.LogWarning(
                "No hay AsteroidBeatManager asignado."
            );

            return;
        }

        // En Dificil, un jugador eliminado ya no puede seguir jugando.
        if (esNivelDificil &&
            ((jugador == 1 && jugador1Eliminado) ||
             (jugador == 2 && jugador2Eliminado)))
        {
            return;
        }

        bool acierto =
            asteroidBeatManager.ComprobarColor(
                color,
                jugador,
                instantePulsacion
            );

        if (!acierto)
        {
            // En Facil y Medio los errores siguen sin penalización.
            if (esNivelDificil)
                RegistrarFallo(jugador, "pulsación incorrecta");

            return;
        }


        if (jugador == 1)
        {
            puntosJ1 +=
                puntosPorAcierto;


            Debug.Log(
                "Jugador 1 acertó " +
                color +
                ". Puntos: " +
                puntosJ1
            );
        }
        else if (jugador == 2)
        {
            puntosJ2 +=
                puntosPorAcierto;


            Debug.Log(
                "Jugador 2 acertó " +
                color +
                ". Puntos: " +
                puntosJ2
            );
        }


        ActualizarPuntos();
    }


    // =========================================================
    // VIDAS: SOLO DIFICIL
    // =========================================================

    public void RegistrarFalloPorAsteroide(int jugador)
    {
        if (!esNivelDificil || !juegoActivo)
            return;

        RegistrarFallo(jugador, "asteroide no acertado");
    }

    private void RegistrarFallo(int jugador, string motivo)
    {
        if (!esNivelDificil || !juegoActivo)
            return;

        int vidasAntes = jugador == 1 ? vidasJ1 : vidasJ2;

        if (jugador == 1)
        {
            if (jugador1Eliminado)
                return;

            vidasJ1 = Mathf.Max(0, vidasJ1 - 1);
            if (vidasJ1 <= 0)
                jugador1Eliminado = true;
        }
        else if (jugador == 2)
        {
            if (jugador2Eliminado)
                return;

            vidasJ2 = Mathf.Max(0, vidasJ2 - 1);
            if (vidasJ2 <= 0)
                jugador2Eliminado = true;
        }
        else
        {
            return;
        }

        ActualizarVidas();

        // Sonido y destello solo cuando se pierde realmente una vida.
        int vidasDespues = jugador == 1 ? vidasJ1 : vidasJ2;
        if (vidasDespues < vidasAntes)
            ReproducirEfectoPerderVida(jugador);

        Debug.Log(
            "FALLO EN DIFICIL | Jugador " + jugador +
            " | Motivo: " + motivo +
            " | Vidas J1: " + vidasJ1 +
            " | Vidas J2: " + vidasJ2
        );

        // Si un jugador pierde sus 3 vidas, el rival gana y termina la partida.
        if (jugador1Eliminado || jugador2Eliminado)
            FinDelJuego();
    }

    private void ReproducirEfectoPerderVida(int jugador)
    {
        if (sonidoPerderVida != null)
        {
            if (audioVidas != null)
                audioVidas.PlayOneShot(sonidoPerderVida);
            else
                AudioSource.PlayClipAtPoint(sonidoPerderVida, Vector3.zero);
        }

        Color colorDestello = jugador == 1 ? colorDestelloJ1 : colorDestelloJ2;

        if (jugador == 1)
        {
            IniciarDestelloVida(textoVidasJ1_1, colorDestello);
            IniciarDestelloVida(textoVidasJ1_2, colorDestello);
        }
        else
        {
            IniciarDestelloVida(textoVidasJ2_1, colorDestello);
            IniciarDestelloVida(textoVidasJ2_2, colorDestello);
        }
    }

    private void IniciarDestelloVida(TextMeshPro texto, Color colorDestello)
    {
        if (texto == null || !texto.gameObject.activeInHierarchy)
            return;

        StartCoroutine(AnimarDestelloVida(texto, colorDestello));
    }

    private IEnumerator AnimarDestelloVida(TextMeshPro texto, Color colorDestello)
    {
        if (texto == null)
            yield break;

        Color colorOriginal = texto.color;
        Vector3 escalaOriginal = texto.transform.localScale;
        float tiempo = 0f;
        float duracion = Mathf.Max(0.05f, duracionDestello);
        float escalaMax = Mathf.Max(1f, escalaMaximaDestello);

        texto.color = colorDestello;
        texto.transform.localScale = escalaOriginal * escalaMax;

        while (tiempo < duracion)
        {
            if (texto == null)
                yield break;

            tiempo += Time.deltaTime;
            float t = Mathf.Clamp01(tiempo / duracion);
            float escalaActual = Mathf.Lerp(escalaMax, 1f, t);

            texto.transform.localScale = escalaOriginal * escalaActual;
            texto.color = Color.Lerp(colorDestello, colorOriginal, t);
            yield return null;
        }

        if (texto != null)
        {
            texto.color = colorOriginal;
            texto.transform.localScale = escalaOriginal;
        }
    }

    private void ActualizarVidas()
    {
        // Asigna los textos OOO que colocaste manualmente en el domo.
        // Cada fallo elimina una O: OOO -> OO -> O -> (vacío).
        string marcadorJ1 = new string('O', Mathf.Clamp(vidasJ1, 0, vidasIniciales));
        string marcadorJ2 = new string('O', Mathf.Clamp(vidasJ2, 0, vidasIniciales));

        // Cada jugador tiene dos textos en pantalla: ambos muestran las mismas vidas.
        if (textoVidasJ1_1 != null)
            textoVidasJ1_1.text = marcadorJ1;

        if (textoVidasJ1_2 != null)
            textoVidasJ1_2.text = marcadorJ1;

        if (textoVidasJ2_1 != null)
            textoVidasJ2_1.text = marcadorJ2;

        if (textoVidasJ2_2 != null)
            textoVidasJ2_2.text = marcadorJ2;
    }

    // =========================================================
    // NUEVO BEAT
    // =========================================================

    public void NuevoBeat()
    {
        Debug.Log("🎵 Nuevo Beat");
    }


    // =========================================================
    // ACTUALIZAR PUNTOS
    // =========================================================

    private void ActualizarPuntos()
    {
        if (textoJ1_1 != null)
        {
            textoJ1_1.text =
                "J1: " +
                puntosJ1;
        }


        if (textoJ1_2 != null)
        {
            textoJ1_2.text =
                "J1: " +
                puntosJ1;
        }


        if (textoJ2_1 != null)
        {
            textoJ2_1.text =
                "J2: " +
                puntosJ2;
        }


        if (textoJ2_2 != null)
        {
            textoJ2_2.text =
                "J2: " +
                puntosJ2;
        }
    }


    // =========================================================
    // ACTUALIZAR TIMER
    // =========================================================

    private void ActualizarTimer()
    {
        string tiempo =
            Mathf.Ceil(
                tiempoRestante
            ).ToString();


        if (textoTimerJ1 != null)
        {
            textoTimerJ1.text =
                tiempo;
        }


        if (textoTimerJ2 != null)
        {
            textoTimerJ2.text =
                tiempo;
        }
    }


    // =========================================================
    // FIN POR ASTEROIDES
    // =========================================================

    public void FinPorAsteroides()
    {
        Debug.Log(
            "💥 Fin por asteroides."
        );


        FinDelJuego();
    }


    // =========================================================
    // FIN DEL JUEGO
    // =========================================================

    public void FinDelJuego()
    {
        // =====================================================
        // EVITA QUE EL FINAL SE EJECUTE DOS VECES
        // =====================================================

        if (!juegoActivo)
            return;


        juegoActivo = false;

        // Si alguien pierde sus vidas en Dificil, activa también el cierre visual.
        if (esNivelDificil &&
            (jugador1Eliminado || jugador2Eliminado) &&
            asteroidBeatManager != null)
        {
            asteroidBeatManager.FinalizarPorVidas();
        }

        // =====================================================
        // DETENER MÚSICA
        // =====================================================

        if (musica != null)
        {
            musica.Stop();
        }


        // =====================================================
        // MOSTRAR PANEL FINAL
        // =====================================================

        if (panelFinal != null)
        {
            panelFinal.SetActive(true);
        }


        // =====================================================
        // DETERMINAR GANADOR
        // =====================================================

        string ganador;
        int puntajeGanador;


        if (esNivelDificil && jugador1Eliminado && !jugador2Eliminado)
        {
            ganador = "JUGADOR 2";
            puntajeGanador = puntosJ2;
        }
        else if (esNivelDificil && jugador2Eliminado && !jugador1Eliminado)
        {
            ganador = "JUGADOR 1";
            puntajeGanador = puntosJ1;
        }
        else if (puntosJ1 > puntosJ2)
        {
            ganador = "JUGADOR 1";
            puntajeGanador = puntosJ1;
        }
        else if (puntosJ2 > puntosJ1)
        {
            ganador = "JUGADOR 2";
            puntajeGanador = puntosJ2;
        }
        else
        {
            ganador = "EMPATE";
            puntajeGanador = puntosJ1;
        }


        // =====================================================
        // UI FINAL
        // =====================================================

        if (textoGanador != null)
        {
            textoGanador.text =
                ganador;
        }


        if (textoPuntajeJ1 != null)
        {
            textoPuntajeJ1.text =
                "JUGADOR 1: " +
                puntosJ1;
        }


        if (textoPuntajeJ2 != null)
        {
            textoPuntajeJ2.text =
                "JUGADOR 2: " +
                puntosJ2;
        }


        // =====================================================
        // TEXTO GANADOR DOMO 3D
        // =====================================================

        // =====================================================
        // RECORD HISTORICO INDEPENDIENTE POR DIFICULTAD
        // =====================================================

        string nombreEscena = SceneManager.GetActiveScene().name;
        string claveRecord;

        switch (nombreEscena)
        {
            case "Facil":
                claveRecord = "AsteroidBeat_Record_Facil";
                break;

            case "Medio":
                claveRecord = "AsteroidBeat_Record_Medio";
                break;

            case "Dificil":
                claveRecord = "AsteroidBeat_Record_Dificil";
                break;

            default:
                claveRecord = "AsteroidBeat_Record_" + nombreEscena;
                Debug.LogWarning(
                    "La escena no coincide con Facil, Medio o Dificil: " +
                    nombreEscena +
                    ". Se guardará un récord independiente con el nombre de la escena."
                );
                break;
        }

        int recordHistorico = PlayerPrefs.GetInt(
            claveRecord,
            0
        );

        int puntajeMayorPartida = Mathf.Max(
            puntosJ1,
            puntosJ2
        );

        if (puntajeMayorPartida > recordHistorico)
        {
            recordHistorico = puntajeMayorPartida;

            PlayerPrefs.SetInt(
                claveRecord,
                recordHistorico
            );

            PlayerPrefs.Save();

            Debug.Log(
                "NUEVO RECORD HISTORICO | " +
                nombreEscena +
                ": " +
                recordHistorico
            );
        }

        // =====================================================
        // TEXTO FINAL DEL DOMO: GANADOR + RECORD
        // =====================================================

        string textoFinalDomo =
            "GANADOR\n" +
            ganador +
            "\nPUNTAJE: " +
            puntajeGanador +
            "\n\nRECORD HISTORICO\n" +
            recordHistorico;


        // =====================================================
        // PRIMER GAME OBJECT
        // =====================================================

        if (ganadorDomo3D != null)
        {
            ganadorDomo3D.SetActive(true);


            TextMeshPro textoDomo1 =
                ganadorDomo3D.GetComponent<TextMeshPro>();


            if (textoDomo1 != null)
            {
                textoDomo1.text =
                    textoFinalDomo;
            }
            else
            {
                Debug.LogWarning(
                    "ganadorDomo3D no tiene un componente " +
                    "TextMeshPro 3D."
                );
            }
        }


        // =====================================================
        // SEGUNDO GAME OBJECT
        // =====================================================

        if (ganadorDomo3D_2 != null)
        {
            ganadorDomo3D_2.SetActive(true);


            TextMeshPro textoDomo2 =
                ganadorDomo3D_2.GetComponent<TextMeshPro>();


            if (textoDomo2 != null)
            {
                textoDomo2.text =
                    textoFinalDomo;
            }
            else
            {
                Debug.LogWarning(
                    "ganadorDomo3D_2 no tiene un componente " +
                    "TextMeshPro 3D."
                );
            }
        }


        // =====================================================
        // DEBUG
        // =====================================================

        Debug.Log(
            "🏆 FIN DEL JUEGO | " +
            ganador +
            " | Puntaje ganador: " +
            puntajeGanador
        );


        // =====================================================
        // ESPERAR 6 SEGUNDOS Y CAMBIAR DE ESCENA
        // =====================================================

        StartCoroutine(
            CambiarEscenaDespuesDeTiempo()
        );
    }


    // =========================================================
    // CAMBIAR DE ESCENA
    // =========================================================

    private IEnumerator CambiarEscenaDespuesDeTiempo()
    {
        // Mantiene visible el ganador y el puntaje
        // durante 6 segundos.

        yield return new WaitForSeconds(
            tiempoAntesDeCambiar
        );


        // Comprobar que haya un nombre de escena.

        if (string.IsNullOrEmpty(nombreSiguienteEscena))
        {
            Debug.LogError(
                "No has escrito el nombre de la siguiente escena."
            );

            yield break;
        }


        Debug.Log(
            "➡ Cambiando a escena: " +
            nombreSiguienteEscena
        );


        SceneManager.LoadScene(
            nombreSiguienteEscena
        );
    }


    // =========================================================
    // REINICIAR TODOS LOS RECORDS HISTORICOS
    // =========================================================

    private const string ClaveReinicioInicialRecords = "AsteroidBeat_RecordsReiniciados_v1";

    private void ReiniciarRecordsAntiguosUnaSolaVez()
    {
        // Esta marca evita borrar los récords nuevos en futuras partidas.
        if (PlayerPrefs.GetInt(ClaveReinicioInicialRecords, 0) == 1)
            return;

        ResetearTodosLosRecordsHistoricos();
        PlayerPrefs.SetInt(ClaveReinicioInicialRecords, 1);
        PlayerPrefs.Save();

        Debug.Log("Récords antiguos borrados una sola vez. Desde ahora se guardarán los nuevos.");
    }

    [ContextMenu("Resetear todos los records historicos")]
    public void ResetearTodosLosRecordsHistoricos()
    {
        // Dejar las tres dificultades explícitamente en cero.
        PlayerPrefs.SetInt("AsteroidBeat_Record_Facil", 0);
        PlayerPrefs.SetInt("AsteroidBeat_Record_Medio", 0);
        PlayerPrefs.SetInt("AsteroidBeat_Record_Dificil", 0);

        // Limpia tambien la clave de la escena final, si se creó anteriormente.
        PlayerPrefs.SetInt("AsteroidBeat_Record_EscenaFinal", 0);

        PlayerPrefs.Save();

        Debug.Log("Récords históricos en 0: Fácil, Medio y Difícil.");
    }


    // =========================================================
    // REINICIAR JUEGO
    // =========================================================

    public void ReiniciarJuego()
    {
        Scene escenaActual =
            SceneManager.GetActiveScene();


        SceneManager.LoadScene(
            escenaActual.name
        );
    }


    // =========================================================
    // CREAR FADE IN
    // =========================================================

    private void CrearFadeIn()
    {
        // =====================================================
        // CANVAS
        // =====================================================

        GameObject canvasObject =
            new GameObject(
                "FadeInCanvas"
            );


        canvasFadeIn =
            canvasObject.AddComponent<
                Canvas
            >();


        canvasFadeIn.renderMode =
            RenderMode.ScreenSpaceOverlay;


        canvasFadeIn.sortingOrder =
            9999;


        canvasObject.AddComponent<
            UnityEngine.UI.CanvasScaler
        >();


        canvasObject.AddComponent<
            UnityEngine.UI.GraphicRaycaster
        >();


        // =====================================================
        // IMAGEN NEGRA
        // =====================================================

        GameObject imagenObject =
            new GameObject(
                "FadeIn"
            );


        imagenObject.transform.SetParent(
            canvasFadeIn.transform,
            false
        );


        imagenFadeIn =
            imagenObject.AddComponent<
                UnityEngine.UI.Image
            >();


        imagenFadeIn.color =
            Color.black;


        // =====================================================
        // OCUPAR TODA LA PANTALLA
        // =====================================================

        RectTransform rect =
            imagenFadeIn.rectTransform;


        rect.anchorMin =
            Vector2.zero;


        rect.anchorMax =
            Vector2.one;


        rect.offsetMin =
            Vector2.zero;


        rect.offsetMax =
            Vector2.zero;


        // =====================================================
        // EMPEZAR COMPLETAMENTE NEGRO
        // =====================================================

        Color color =
            Color.black;

        color.a = 1f;

        imagenFadeIn.color =
            color;
    }


    // =========================================================
    // FADE IN
    // =========================================================

    private IEnumerator FadeIn()
    {
        if (imagenFadeIn == null)
            yield break;


        float tiempo = 0f;


        Color color =
            Color.black;


        color.a = 1f;


        imagenFadeIn.color =
            color;


        // =====================================================
        // PASAR DE NEGRO A TRANSPARENTE
        // =====================================================

        while (
            tiempo <
            duracionFadeIn
        )
        {
            tiempo +=
                Time.deltaTime;


            float progreso =
                Mathf.Clamp01(
                    tiempo /
                    duracionFadeIn
                );


            float alpha =
                1f -
                progreso;


            color.a =
                alpha;


            imagenFadeIn.color =
                color;


            yield return null;
        }


        // =====================================================
        // ASEGURAR TRANSPARENCIA TOTAL
        // =====================================================

        color.a = 0f;

        imagenFadeIn.color =
            color;


        // =====================================================
        // ELIMINAR CANVAS
        // =====================================================

        Destroy(
            canvasFadeIn.gameObject
        );
    }
}
