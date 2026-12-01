using UnityEngine;

public class Distribuir : MonoBehaviour
{
    [Header("CAMARA")]
    public Camera camara;

    [Header("CENTRO ORBITAL")]
    public Transform centroOrbita;

    [Header("ASTEROIDES")]
    public Transform[] asteroides;


    // ============================================================
    // ORBITAS
    // ============================================================

    [Header("ORBITAS")]

    public float radioOrbita1 = 20f;
    public float radioOrbita2 = 45f;
    public float radioOrbita3 = 72f;
    public float radioOrbita4 = 100f;


    // ============================================================
    // VELOCIDAD
    // ============================================================

    [Header("VELOCIDAD")]

    public float velocidadMinima = 3f;
    public float velocidadMaxima = 6f;


    // ============================================================
    // PROFUNDIDAD
    // ============================================================

    [Header("PROFUNDIDAD")]

    public float profundidadMaxima = 1.5f;


    // ============================================================
    // TAMAÑO
    // ============================================================

    [Header("TAMAÑO")]

    public float escalaMinima = 0.22f;
    public float escalaMaxima = 0.45f;


    // ============================================================
    // ROTACION
    // ============================================================

    [Header("ROTACION PROPIA")]

    public bool rotacionAleatoria = true;

    public float rotacionMinima = 1f;
    public float rotacionMaxima = 4f;


    // ============================================================
    // DIRECCION
    // ============================================================

    [Header("DIRECCION")]

    [Range(0f, 1f)]
    public float porcentajeSentidoContrario = 0.10f;


    // ============================================================
    // SEMILLA
    // ============================================================

    [Header("SEMILLA")]

    public bool usarSemilla = true;

    public int semilla = 12345;


    // ============================================================
    // DATOS
    // ============================================================

    private float[] radios;
    private float[] angulos;
    private float[] velocidades;
    private float[] profundidades;
    private float[] rotaciones;


    // ============================================================
    // START
    // ============================================================

    void Start()
    {
        if (camara == null)
            camara = Camera.main;

        if (centroOrbita == null)
            centroOrbita = transform;

        if (usarSemilla)
            Random.InitState(semilla);

        DistribuirTodos();
    }


    // ============================================================
    // UPDATE
    // ============================================================

    void Update()
    {
        if (asteroides == null || asteroides.Length == 0)
            return;

        MoverAsteroides();
        RotarAsteroides();
    }


    // ============================================================
    // DISTRIBUIR
    // ============================================================

    public void DistribuirTodos()
    {
        if (centroOrbita == null)
        {
            Debug.LogError("No hay Centro Orbita.");
            return;
        }

        if (asteroides == null || asteroides.Length == 0)
        {
            Debug.LogError("No hay asteroides.");
            return;
        }


        int cantidad = asteroides.Length;


        radios = new float[cantidad];
        angulos = new float[cantidad];
        velocidades = new float[cantidad];
        profundidades = new float[cantidad];
        rotaciones = new float[cantidad];


        // ========================================================
        // DISTRIBUCION
        // ========================================================

        for (int i = 0; i < cantidad; i++)
        {
            if (asteroides[i] == null)
                continue;


            // ====================================================
            // ORBITA
            // ====================================================

            int orbita;

            int posicionEnOrbita;

            int cantidadEnOrbita;


            // 23 ASTEROIDES
            //
            // ORBITA 1 = 3
            // ORBITA 2 = 6
            // ORBITA 3 = 7
            // ORBITA 4 = 7

            if (i < 3)
            {
                orbita = 0;
                posicionEnOrbita = i;
                cantidadEnOrbita = 3;
            }
            else if (i < 9)
            {
                orbita = 1;
                posicionEnOrbita = i - 3;
                cantidadEnOrbita = 6;
            }
            else if (i < 16)
            {
                orbita = 2;
                posicionEnOrbita = i - 9;
                cantidadEnOrbita = 7;
            }
            else
            {
                orbita = 3;
                posicionEnOrbita = i - 16;
                cantidadEnOrbita = 7;
            }


            // ====================================================
            // RADIO
            // ====================================================

            if (orbita == 0)
                radios[i] = radioOrbita1;

            else if (orbita == 1)
                radios[i] = radioOrbita2;

            else if (orbita == 2)
                radios[i] = radioOrbita3;

            else
                radios[i] = radioOrbita4;


            // ====================================================
            // ANGULO
            // ====================================================

            float separacion =
                360f / cantidadEnOrbita;


            angulos[i] =
                posicionEnOrbita * separacion;


            // ====================================================
            // OFFSET POR ORBITA
            // ====================================================
            //
            // Esto evita que los asteroides de diferentes
            // órbitas queden exactamente alineados.

            if (orbita == 1)
                angulos[i] += 30f;

            else if (orbita == 2)
                angulos[i] += 15f;

            else if (orbita == 3)
                angulos[i] += 40f;


            // ====================================================
            // VELOCIDAD
            // ====================================================

            velocidades[i] =
                Random.Range(
                    velocidadMinima,
                    velocidadMaxima
                );


            // Algunos se mueven al contrario

            if (Random.value <
                porcentajeSentidoContrario)
            {
                velocidades[i] *= -1f;
            }


            // ====================================================
            // PROFUNDIDAD
            // ====================================================

            // MUY pequeña para evitar que se tapen

            profundidades[i] =
                Random.Range(
                    -profundidadMaxima,
                    profundidadMaxima
                );


            // ====================================================
            // ROTACION
            // ====================================================

            rotaciones[i] =
                Random.Range(
                    rotacionMinima,
                    rotacionMaxima
                );


            // ====================================================
            // TAMAÑO
            // ====================================================

            float escala =
                Random.Range(
                    escalaMinima,
                    escalaMaxima
                );

            asteroides[i].localScale =
                Vector3.one * escala;


            // ====================================================
            // ROTACION INICIAL
            // ====================================================

            if (rotacionAleatoria)
            {
                asteroides[i].rotation =
                    Random.rotation;
            }


            // ====================================================
            // POSICION
            // ====================================================

            ActualizarPosicion(
                i,
                0f
            );
        }
    }


    // ============================================================
    // MOVER
    // ============================================================

    void MoverAsteroides()
    {
        for (int i = 0; i < asteroides.Length; i++)
        {
            if (asteroides[i] == null)
                continue;

            ActualizarPosicion(
                i,
                Time.time
            );
        }
    }


    // ============================================================
    // POSICION
    // ============================================================

    void ActualizarPosicion(
        int i,
        float tiempo
    )
    {
        float angulo =
            angulos[i] +
            tiempo * velocidades[i];


        float radianes =
            angulo * Mathf.Deg2Rad;


        Vector3 posicion;


        // ========================================================
        // ORBITA FRENTE A CAMARA
        // ========================================================

        if (camara != null)
        {
            Vector3 derecha =
                camara.transform.right;

            Vector3 arriba =
                camara.transform.up;

            Vector3 adelante =
                camara.transform.forward;


            posicion =
                derecha *
                (Mathf.Cos(radianes) * radios[i]);


            posicion +=
                arriba *
                (Mathf.Sin(radianes) * radios[i]);


            // Pequeña profundidad

            posicion +=
                adelante *
                profundidades[i];
        }
        else
        {
            posicion = new Vector3(
                Mathf.Cos(radianes) * radios[i],
                Mathf.Sin(radianes) * radios[i],
                profundidades[i]
            );
        }


        // ========================================================
        // POSICION FINAL
        // ========================================================

        asteroides[i].position =
            centroOrbita.position +
            posicion;
    }


    // ============================================================
    // ROTACION
    // ============================================================

    void RotarAsteroides()
    {
        for (int i = 0; i < asteroides.Length; i++)
        {
            if (asteroides[i] == null)
                continue;


            float velocidad =
                rotaciones[i];


            asteroides[i].Rotate(
                Vector3.up,
                velocidad * Time.deltaTime,
                Space.Self
            );


            asteroides[i].Rotate(
                Vector3.right,
                velocidad *
                0.35f *
                Time.deltaTime,
                Space.Self
            );
        }
    }


    // ============================================================
    // REDISTRIBUIR
    // ============================================================

    [ContextMenu("Redistribuir Asteroides")]
    public void RedistribuirDesdeInspector()
    {
        if (usarSemilla)
            Random.InitState(semilla);

        DistribuirTodos();
    }
}