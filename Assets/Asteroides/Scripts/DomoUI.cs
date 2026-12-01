using UnityEngine;
using System.Collections;

public class DomoUIProcedural : MonoBehaviour
{
    // =========================================================
    // REFERENCIAS
    // =========================================================

    [Header("REFERENCIAS")]

    [Tooltip("Quad que tiene el DomeMasterShader.")]
    public Transform quad;

    [Tooltip("Centro opcional del domo.")]
    public Transform domoRigCenter;


    // =========================================================
    // TRANSFORM DEL HUD
    // =========================================================

    [Header("TRANSFORM DEL HUD")]

    [Tooltip("Usar la posición, rotación y escala que tú acomodaste.")]
    public bool usarTransformManual = true;

    public Vector3 posicionManual =
        new Vector3(-0.18f, 3.17f, 7.51f);

    public Vector3 rotacionManual =
        new Vector3(-171.4f, -1.37f, -170.48f);

    public float escalaManual = 1.489f;


    // =========================================================
    // ARO PRINCIPAL
    // =========================================================

    [Header("ARO PRINCIPAL")]

    [Range(32, 256)]
    public int segmentos = 128;

    [Range(0.50f, 0.98f)]
    public float porcentajeDiametro = 0.90f;

    [Range(0.001f, 2f)]
    public float distanciaDelQuad = 0.12f;

    [Tooltip("Grosor del aro.")]
    [Range(0.01f, 0.30f)]
    public float grosorAnillo = 0.14f;

    public Color colorAnillo =
        new Color(0.02f, 0.05f, 1f, 0.95f);


    // =========================================================
    // ARO INTERIOR
    // =========================================================

    [Header("ARO INTERIOR")]

    public bool crearAnilloInterior = false;

    [Range(0.50f, 0.98f)]
    public float porcentajeAnilloInterior = 0.82f;

    [Range(0.003f, 0.10f)]
    public float grosorAnilloInterior = 0.018f;

    public Color colorAnilloInterior =
        new Color(0.1f, 0.4f, 1f, 0.45f);


    // =========================================================
    // TIMER
    // =========================================================

    [Header("TIMER")]

    public string textoTimer = "Timer";

    public Color colorTimer = Color.white;

    [Range(10f, 100f)]
    public float tamañoTimer = 42f;

    [Range(-2f, 2f)]
    public float posicionTimerY = 0.15f;

    [Range(0.001f, 0.2f)]
    public float escalaTextoTimer = 0.045f;


    // =========================================================
    // JUGADOR 1
    // =========================================================

    [Header("JUGADOR 1")]

    [Tooltip("Arrastra aquí el objeto J1 desde la Hierarchy.")]
    public Transform jugador1;

    [Tooltip("Ángulo inicial de J1.")]
    [Range(0f, 360f)]
    public float anguloJ1 = 210f;

    [Tooltip("Velocidad de movimiento de J1 alrededor del aro.")]
    [Range(-100f, 100f)]
    public float velocidadJ1 = 0f;

    [Tooltip("Distancia de J1 respecto al centro del aro.")]
    [Range(0.70f, 1.10f)]
    public float posicionJ1EnAro = 0.82f;


    // =========================================================
    // JUGADOR 2
    // =========================================================

    [Header("JUGADOR 2")]

    [Tooltip("Arrastra aquí el objeto J2 desde la Hierarchy.")]
    public Transform jugador2;

    [Tooltip("Ángulo inicial de J2.")]
    [Range(0f, 360f)]
    public float anguloJ2 = 30f;

    [Tooltip("Velocidad de movimiento de J2 alrededor del aro.")]
    [Range(-100f, 100f)]
    public float velocidadJ2 = 0f;

    [Tooltip("Distancia de J2 respecto al centro del aro.")]
    [Range(0.70f, 1.10f)]
    public float posicionJ2EnAro = 0.82f;


    // =========================================================
    // ORIENTACIÓN DE LOS JUGADORES
    // =========================================================

    [Header("ORIENTACIÓN JUGADORES")]

    [Tooltip("Hace que J1 y J2 giren siguiendo el círculo.")]
    public bool girarTextoConAro = true;

    [Tooltip("Rotación adicional del texto.")]
    public float offsetRotacionTexto = 90f;


    // =========================================================
    // GIRO DEL HUD
    // =========================================================

    [Header("GIRO DEL HUD")]

    public bool girarHUD = false;

    [Range(-10f, 10f)]
    public float velocidadGiro = 1f;


    // =========================================================
    // OPCIONES
    // =========================================================

    [Header("OPCIONES")]

    public bool construirAlIniciar = true;

    public bool limpiarAnterior = true;


    // =========================================================
    // VARIABLES INTERNAS
    // =========================================================

    private GameObject root;

    private LineRenderer anilloPrincipal;

    private LineRenderer anilloInterior;

    private TextMesh textoTimerUI;

    private float radioActual;


    // =========================================================
    // START
    // =========================================================

    private void Start()
    {
        if (construirAlIniciar)
        {
            ConstruirUI();
        }
    }


    // =========================================================
    // UPDATE
    // =========================================================

    private void Update()
    {
        if (root == null)
            return;


        // -----------------------------------------------------
        // MOVER J1
        // -----------------------------------------------------

        if (jugador1 != null)
        {
            anguloJ1 +=
                velocidadJ1 *
                Time.deltaTime;

            ActualizarJugador(
                jugador1,
                anguloJ1,
                posicionJ1EnAro
            );
        }


        // -----------------------------------------------------
        // MOVER J2
        // -----------------------------------------------------

        if (jugador2 != null)
        {
            anguloJ2 +=
                velocidadJ2 *
                Time.deltaTime;

            ActualizarJugador(
                jugador2,
                anguloJ2,
                posicionJ2EnAro
            );
        }


        // -----------------------------------------------------
        // GIRO GENERAL DEL HUD
        // -----------------------------------------------------

        if (girarHUD)
        {
            root.transform.Rotate(
                Vector3.forward,
                velocidadGiro *
                Time.deltaTime,
                Space.Self
            );
        }
    }


    // =========================================================
    // CONSTRUIR UI
    // =========================================================

    [ContextMenu("CONSTRUIR UI DEL DOMO")]

    public void ConstruirUI()
    {
        if (quad == null)
        {
            Debug.LogError(
                "[DomoUIProcedural] ERROR: " +
                "No has asignado el Quad."
            );

            return;
        }


        // -----------------------------------------------------
        // LIMPIAR
        // -----------------------------------------------------

        if (limpiarAnterior)
        {
            LimpiarUI();
        }


        // -----------------------------------------------------
        // RADIO
        // -----------------------------------------------------

        CalcularRadio();


        // -----------------------------------------------------
        // ROOT
        // -----------------------------------------------------

        root =
            new GameObject(
                "DOMO_UI_PROCEDURAL"
            );


        // -----------------------------------------------------
        // TRANSFORM MANUAL
        // -----------------------------------------------------

        if (usarTransformManual)
        {
            root.transform.position =
                posicionManual;

            root.transform.rotation =
                Quaternion.Euler(
                    rotacionManual
                );

            root.transform.localScale =
                Vector3.one *
                escalaManual;
        }
        else
        {
            root.transform.position =
                quad.position +
                quad.forward *
                distanciaDelQuad;

            root.transform.rotation =
                quad.rotation;

            root.transform.localScale =
                Vector3.one;
        }


        // -----------------------------------------------------
        // ARO
        // -----------------------------------------------------

        CrearAnilloPrincipal();


        // -----------------------------------------------------
        // ARO INTERIOR
        // -----------------------------------------------------

        if (crearAnilloInterior)
        {
            CrearAnilloInterior();
        }


        // -----------------------------------------------------
        // TIMER
        // -----------------------------------------------------

        CrearTimer();


        // -----------------------------------------------------
        // COLOCAR JUGADORES
        // -----------------------------------------------------

        if (jugador1 != null)
        {
            PrepararJugador(
                jugador1
            );

            ActualizarJugador(
                jugador1,
                anguloJ1,
                posicionJ1EnAro
            );
        }


        if (jugador2 != null)
        {
            PrepararJugador(
                jugador2
            );

            ActualizarJugador(
                jugador2,
                anguloJ2,
                posicionJ2EnAro
            );
        }


        Debug.Log(
            "[DomoUIProcedural] UI creada correctamente."
        );
    }


    // =========================================================
    // CALCULAR RADIO
    // =========================================================

    private void CalcularRadio()
    {
        Vector3 escala =
            quad.lossyScale;


        float ancho =
            Mathf.Abs(
                escala.x
            );


        float alto =
            Mathf.Abs(
                escala.y
            );


        float diametro =
            Mathf.Min(
                ancho,
                alto
            ) *
            porcentajeDiametro;


        radioActual =
            diametro *
            0.5f;
    }


    // =========================================================
    // CREAR ARO PRINCIPAL
    // =========================================================

    private void CrearAnilloPrincipal()
    {
        GameObject objeto =
            new GameObject(
                "ANILLO_PRINCIPAL"
            );


        objeto.transform.SetParent(
            root.transform,
            false
        );


        anilloPrincipal =
            objeto.AddComponent<
                LineRenderer
            >();


        ConfigurarLineRenderer(
            anilloPrincipal,
            radioActual,
            grosorAnillo,
            colorAnillo
        );
    }


    // =========================================================
    // CREAR ARO INTERIOR
    // =========================================================

    private void CrearAnilloInterior()
    {
        GameObject objeto =
            new GameObject(
                "ANILLO_INTERIOR"
            );


        objeto.transform.SetParent(
            root.transform,
            false
        );


        anilloInterior =
            objeto.AddComponent<
                LineRenderer
            >();


        ConfigurarLineRenderer(
            anilloInterior,

            radioActual *
            porcentajeAnilloInterior,

            grosorAnilloInterior,

            colorAnilloInterior
        );
    }


    // =========================================================
    // CONFIGURAR LINE RENDERER
    // =========================================================

    private void ConfigurarLineRenderer(
        LineRenderer line,
        float radio,
        float grosor,
        Color color)
    {
        line.useWorldSpace =
            false;


        line.loop =
            true;


        line.positionCount =
            segmentos;


        line.startWidth =
            grosor;


        line.endWidth =
            grosor;


        line.numCapVertices =
            8;


        line.numCornerVertices =
            8;


        line.startColor =
            color;


        line.endColor =
            color;


        // -----------------------------------------------------
        // MATERIAL
        // -----------------------------------------------------

        Shader shader =
            Shader.Find(
                "Sprites/Default"
            );


        if (shader != null)
        {
            Material material =
                new Material(
                    shader
                );


            material.color =
                color;


            line.material =
                material;
        }


        // -----------------------------------------------------
        // CÍRCULO
        // -----------------------------------------------------

        for (
            int i = 0;
            i < segmentos;
            i++
        )
        {
            float t =
                (float)i /
                segmentos;


            float angulo =
                t *
                Mathf.PI *
                2f;


            float x =
                Mathf.Cos(
                    angulo
                ) *
                radio;


            float y =
                Mathf.Sin(
                    angulo
                ) *
                radio;


            line.SetPosition(
                i,

                new Vector3(
                    x,
                    y,
                    0f
                )
            );
        }
    }


    // =========================================================
    // CREAR TIMER
    // =========================================================

    private void CrearTimer()
    {
        GameObject objeto =
            CrearTexto3D(
                "TIMER",
                textoTimer,

                new Vector3(
                    0f,
                    posicionTimerY,
                    -0.04f
                ),

                colorTimer,

                tamañoTimer,

                escalaTextoTimer
            );


        textoTimerUI =
            objeto.GetComponent<
                TextMesh
            >();


        if (textoTimerUI != null)
        {
            textoTimerUI.anchor =
                TextAnchor.MiddleCenter;

            textoTimerUI.alignment =
                TextAlignment.Center;
        }
    }


    // =========================================================
    // PREPARAR JUGADOR
    // =========================================================

    private void PrepararJugador(
        Transform jugador)
    {
        if (jugador == null)
            return;


        // -----------------------------------------------------
        // IMPORTANTE:
        // LO HACEMOS HIJO DEL HUD
        // -----------------------------------------------------

        jugador.SetParent(
            root.transform,
            false
        );


        jugador.localScale =
            Vector3.one;
    }


    // =========================================================
    // ACTUALIZAR POSICIÓN JUGADOR
    // =========================================================

    private void ActualizarJugador(
        Transform jugador,
        float anguloGrados,
        float porcentajeRadio)
    {
        if (
            jugador == null ||
            root == null
        )
        {
            return;
        }


        // -----------------------------------------------------
        // CONVERTIR ÁNGULO
        // -----------------------------------------------------

        float angulo =
            anguloGrados *
            Mathf.Deg2Rad;


        // -----------------------------------------------------
        // RADIO
        // -----------------------------------------------------

        float radio =
            radioActual *
            porcentajeRadio;


        // -----------------------------------------------------
        // POSICIÓN SOBRE EL ARO
        // -----------------------------------------------------

        float x =
            Mathf.Cos(
                angulo
            ) *
            radio;


        float y =
            Mathf.Sin(
                angulo
            ) *
            radio;


        jugador.localPosition =
            new Vector3(
                x,
                y,
                -0.08f
            );


        // -----------------------------------------------------
        // GIRAR TEXTO SIGUIENDO EL ARO
        // -----------------------------------------------------

        if (girarTextoConAro)
        {
            jugador.localRotation =
                Quaternion.Euler(
                    0f,
                    0f,

                    anguloGrados +
                    offsetRotacionTexto
                );
        }
    }


    // =========================================================
    // CREAR TEXTO 3D
    // =========================================================

    private GameObject CrearTexto3D(
        string nombre,
        string contenido,
        Vector3 posicion,
        Color color,
        float tamaño,
        float escala)
    {
        GameObject objeto =
            new GameObject(
                nombre
            );


        objeto.transform.SetParent(
            root.transform,
            false
        );


        objeto.transform.localPosition =
            posicion;


        objeto.transform.localScale =
            Vector3.one *
            escala;


        TextMesh texto =
            objeto.AddComponent<
                TextMesh
            >();


        texto.text =
            contenido;


        texto.fontSize =
            Mathf.RoundToInt(
                tamaño
            );


        texto.characterSize =
            1f;


        texto.color =
            color;


        texto.anchor =
            TextAnchor.MiddleCenter;


        texto.alignment =
            TextAlignment.Center;


        texto.fontStyle =
            FontStyle.Normal;


        Font fuente =
            Resources.GetBuiltinResource<Font>(
                "Arial.ttf"
            );


        if (fuente == null)
        {
            fuente =
                Resources.GetBuiltinResource<Font>(
                    "LegacyRuntime.ttf"
                );
        }


        if (fuente != null)
        {
            texto.font =
                fuente;
        }


        return objeto;
    }


    // =========================================================
    // ACTUALIZAR TIMER
    // =========================================================

    public void ActualizarTimer(
        string valor)
    {
        if (
            textoTimerUI != null
        )
        {
            textoTimerUI.text =
                valor;
        }
    }


    // =========================================================
    // BEAT
    // =========================================================

    public void ActivarBeat()
    {
        if (root == null)
            return;


        StopAllCoroutines();


        StartCoroutine(
            AnimacionBeat()
        );
    }


    private IEnumerator AnimacionBeat()
    {
        Vector3 escalaOriginal =
            root.transform.localScale;


        root.transform.localScale =
            escalaOriginal *
            1.035f;


        float tiempo =
            0f;


        float duracion =
            0.12f;


        while (
            tiempo <
            duracion
        )
        {
            tiempo +=
                Time.deltaTime;


            float t =
                tiempo /
                duracion;


            root.transform.localScale =
                Vector3.Lerp(
                    escalaOriginal *
                    1.035f,

                    escalaOriginal,

                    t
                );


            yield return null;
        }


        root.transform.localScale =
            escalaOriginal;
    }


    // =========================================================
    // ANIMACIÓN FINAL
    // =========================================================

    public void ActivarFinal()
    {
        if (root == null)
            return;


        StopAllCoroutines();


        StartCoroutine(
            AnimacionFinal()
        );
    }


    private IEnumerator AnimacionFinal()
    {
        if (root == null)
            yield break;


        Vector3 escalaOriginal =
            root.transform.localScale;


        float tiempo =
            0f;


        float duracion =
            0.7f;


        while (
            tiempo <
            duracion
        )
        {
            tiempo +=
                Time.deltaTime;


            float t =
                tiempo /
                duracion;


            float pulso =
                1f +
                Mathf.Sin(
                    t *
                    Mathf.PI *
                    3f
                ) *
                0.08f;


            root.transform.localScale =
                escalaOriginal *
                pulso;


            yield return null;
        }


        root.transform.localScale =
            escalaOriginal;
    }


    // =========================================================
    // LIMPIAR UI
    // =========================================================

    [ContextMenu("LIMPIAR UI")]

    public void LimpiarUI()
    {
        GameObject anterior =
            GameObject.Find(
                "DOMO_UI_PROCEDURAL"
            );


        if (anterior != null)
        {
            DestroyImmediate(
                anterior
            );
        }


        root =
            null;


        anilloPrincipal =
            null;


        anilloInterior =
            null;


        textoTimerUI =
            null;
    }
}