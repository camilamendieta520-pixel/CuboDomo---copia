using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class SelectorNivel : MonoBehaviour
{
    // ============================================================
    // ☄️ ASTEROIDES
    // ============================================================

    [Header("☄️ ASTEROIDES")]

    public GameObject asteroideFacil;
    public GameObject asteroideMedio;
    public GameObject asteroideDificil;


    // ============================================================
    // 🔘 BOTONES — DOS POR CADA NIVEL
    // ============================================================

    [Header("🔘 BOTONES FÁCIL")]

    public Button botonFacilArriba;
    public Button botonFacilAbajo;


    [Header("🔘 BOTONES MEDIO")]

    public Button botonMedioArriba;
    public Button botonMedioAbajo;


    [Header("🔘 BOTONES DIFÍCIL")]

    public Button botonDificilArriba;
    public Button botonDificilAbajo;


    // ============================================================
    // 🎨 COLORES
    // ============================================================

    [Header("🎨 COLORES")]

    public Color colorFacil =
        new Color(1f, 0.35f, 0.02f);

    public Color colorMedio =
        new Color(0.65f, 0.02f, 1f);

    public Color colorDificil =
        new Color(1f, 0.02f, 0.02f);


    // ============================================================
    // ⏱️ TIEMPO
    // ============================================================

    [Header("⏱️ TIEMPO")]

    public float tiempoPorNivel = 3f;


    // ============================================================
    // ✨ BRILLO / ZOOM
    // ============================================================

    [Header("✨ BRILLO / ZOOM")]

    [Tooltip("Multiplicador de profundidad SOLO en Z")]
    public float escalaSeleccionada = 1.12f;

    [Tooltip("Velocidad del pulso")]
    public float velocidadPulso = 3f;

    [Tooltip("Brillo normal")]
    public float brilloNormal = 1.2f;

    [Tooltip("Brillo cuando está seleccionado")]
    public float brilloSeleccionado = 5f;


    // ============================================================
    // 💥 EXPLOSIÓN
    // ============================================================

    [Header("💥 EXPLOSIÓN")]

    public float duracionExplosion = 0.7f;

    public int cantidadFragmentos = 30;

    public float distanciaExplosion = 2.5f;

    public float tamañoFragmento = 0.08f;

    public float brilloExplosion = 8f;


    // ============================================================
    // 🎵 MÚSICA
    // ============================================================

    [Header("🎵 MÚSICA")]

    public AudioSource musica;


    // ============================================================
    // 🔊 SONIDO EXPLOSIÓN
    // ============================================================

    [Header("🔊 SONIDO")]

    public AudioSource sonidoExplosion;


    // ============================================================
    // 🎮 ESCENAS
    // ============================================================

    [Header("🎮 ESCENAS")]

    public string escenaFacil = "NivelFacil";

    public string escenaMedio = "NivelMedio";

    public string escenaDificil = "NivelDificil";


    // ============================================================
    // VARIABLES
    // ============================================================

    private GameObject[] asteroides;

    private Button[][] botones;

    private Color[] colores;

    private Material[] materiales;

    // Guarda las escalas EXACTAS originales
    private Vector3[] escalasOriginales;

    private int nivelActual = 0;

    private float tiempo = 0f;

    private bool explotando = false;


    // ============================================================
    // START
    // ============================================================

    private void Start()
    {
        // ========================================================
        // ASTEROIDES
        // ========================================================

        asteroides = new GameObject[]
        {
            asteroideFacil,
            asteroideMedio,
            asteroideDificil
        };


        // ========================================================
        // DOS BOTONES POR NIVEL
        // ========================================================

        botones = new Button[3][];

        botones[0] = new Button[]
        {
            botonFacilArriba,
            botonFacilAbajo
        };

        botones[1] = new Button[]
        {
            botonMedioArriba,
            botonMedioAbajo
        };

        botones[2] = new Button[]
        {
            botonDificilArriba,
            botonDificilAbajo
        };


        // ========================================================
        // COLORES
        // ========================================================

        colores = new Color[]
        {
            colorFacil,
            colorMedio,
            colorDificil
        };


        // ========================================================
        // MATERIALES
        // ========================================================

        materiales = new Material[3];


        // ========================================================
        // ESCALAS ORIGINALES
        // ========================================================

        escalasOriginales = new Vector3[3];


        for (int i = 0; i < 3; i++)
        {
            if (asteroides[i] == null)
                continue;


            // Guardamos la escala exacta que ya tiene
            // el asteroide en Unity.

            escalasOriginales[i] =
                asteroides[i]
                    .transform
                    .localScale;


            Renderer renderer =
                asteroides[i]
                    .GetComponentInChildren<Renderer>();


            if (renderer != null)
            {
                materiales[i] =
                    renderer.material;

                PrepararMaterial(
                    materiales[i]
                );
            }
        }


        // ========================================================
        // PRIMER NIVEL
        // ========================================================

        nivelActual = 0;

        tiempo = 0f;


        ActualizarVisual();


        // ========================================================
        // MÚSICA
        // ========================================================

        if (musica != null)
        {
            musica.loop = true;

            if (!musica.isPlaying)
                musica.Play();
        }
    }


    // ============================================================
    // UPDATE
    // ============================================================

    private void Update()
    {
        if (explotando)
            return;


        // ========================================================
        // CONTADOR
        // ========================================================

        tiempo += Time.deltaTime;


        if (tiempo >= tiempoPorNivel)
        {
            CambiarNivel();
        }


        // ========================================================
        // PULSO DEL ASTEROIDE
        // ========================================================

        AnimarSeleccion();


        // ========================================================
        // ENTER
        // ========================================================

        if (
            Input.GetKeyDown(KeyCode.Return) ||
            Input.GetKeyDown(KeyCode.KeypadEnter)
        )
        {
            SeleccionarNivel();
        }
    }


    // ============================================================
    // 🔄 CAMBIAR NIVEL
    // ============================================================

    private void CambiarNivel()
    {
        nivelActual++;


        if (nivelActual >= 3)
            nivelActual = 0;


        tiempo = 0f;


        ActualizarVisual();
    }


    // ============================================================
    // ✨ ACTUALIZAR VISUAL
    // ============================================================

    private void ActualizarVisual()
    {
        for (int i = 0; i < 3; i++)
        {
            if (asteroides[i] == null)
                continue;


            bool seleccionado =
                i == nivelActual;


            // ====================================================
            // ☄️ ESCALA
            //
            // MUY IMPORTANTE:
            // X NO CAMBIA
            // Y NO CAMBIA
            // SOLO Z CAMBIA
            // ====================================================

            Vector3 escalaOriginal =
                escalasOriginales[i];


            float zoomZ =
                seleccionado
                ? escalaSeleccionada
                : 1f;


            asteroides[i]
                .transform
                .localScale =
                new Vector3(
                    escalaOriginal.x,
                    escalaOriginal.y,
                    escalaOriginal.z * zoomZ
                );


            // ====================================================
            // ✨ MATERIAL
            // ====================================================

            if (materiales[i] != null)
            {
                AplicarBrillo(
                    materiales[i],
                    colores[i],
                    seleccionado
                    ? brilloSeleccionado
                    : brilloNormal
                );
            }


            // ====================================================
            // 🔘 LOS DOS BOTONES
            // ====================================================

            for (int b = 0; b < 2; b++)
            {
                if (botones[i][b] == null)
                    continue;


                Image imagen =
                    botones[i][b]
                        .GetComponent<Image>();


                if (imagen == null)
                    continue;


                if (seleccionado)
                {
                    imagen.color =
                        colores[i];
                }
                else
                {
                    imagen.color =
                        new Color(
                            colores[i].r * 0.35f,
                            colores[i].g * 0.35f,
                            colores[i].b * 0.35f,
                            1f
                        );
                }
            }
        }
    }


    // ============================================================
    // ✨ ANIMAR SELECCIÓN
    // ============================================================

    private void AnimarSeleccion()
    {
        if (asteroides[nivelActual] == null)
            return;


        // ========================================================
        // PULSO
        // ========================================================

        float pulso =
            (
                Mathf.Sin(
                    Time.time *
                    velocidadPulso
                ) + 1f
            ) * 0.5f;


        // ========================================================
        // ZOOM
        //
        // SOLO Z
        // ========================================================

        float escalaPulso =
            Mathf.Lerp(
                1f,
                escalaSeleccionada,
                0.75f +
                pulso * 0.25f
            );


        Vector3 escalaOriginal =
            escalasOriginales[nivelActual];


        asteroides[nivelActual]
            .transform
            .localScale =
            new Vector3(
                escalaOriginal.x,
                escalaOriginal.y,
                escalaOriginal.z *
                escalaPulso
            );


        // ========================================================
        // BRILLO
        // ========================================================

        if (materiales[nivelActual] != null)
        {
            float brillo =
                Mathf.Lerp(
                    brilloSeleccionado * 0.65f,
                    brilloSeleccionado * 1.25f,
                    pulso
                );


            AplicarBrillo(
                materiales[nivelActual],
                colores[nivelActual],
                brillo
            );
        }
    }


    // ============================================================
    // 🎨 PREPARAR MATERIAL
    // ============================================================

    private void PrepararMaterial(
        Material material
    )
    {
        if (material == null)
            return;


        if (
            material.HasProperty(
                "_EmissionColor"
            )
        )
        {
            material.EnableKeyword(
                "_EMISSION"
            );
        }
    }


    // ============================================================
    // 💡 APLICAR BRILLO
    // ============================================================

    private void AplicarBrillo(
        Material material,
        Color color,
        float intensidad
    )
    {
        if (material == null)
            return;


        if (
            material.HasProperty(
                "_EmissionColor"
            )
        )
        {
            material.SetColor(
                "_EmissionColor",
                color * intensidad
            );
        }
    }


    // ============================================================
    // ⌨️ SELECCIONAR NIVEL
    // ============================================================

    private void SeleccionarNivel()
    {
        if (explotando)
            return;


        explotando = true;


        StartCoroutine(
            ExplosionYEntrada()
        );
    }


    // ============================================================
    // 💥 EXPLOSIÓN + ENTRADA
    // ============================================================

    private IEnumerator ExplosionYEntrada()
    {
        GameObject asteroide =
            asteroides[nivelActual];


        if (asteroide == null)
        {
            CargarEscena();

            yield break;
        }


        // ========================================================
        // POSICIÓN ACTUAL
        // ========================================================

        Vector3 centroExplosion =
            asteroide
                .transform
                .position;


        // ========================================================
        // 🔊 SONIDO
        // ========================================================

        if (sonidoExplosion != null)
        {
            sonidoExplosion.Play();
        }


        // ========================================================
        // 💥 CREAR EXPLOSIÓN
        // ========================================================

        CrearExplosion(
            centroExplosion,
            colores[nivelActual]
        );


        // ========================================================
        // ☄️ DESAPARECER ASTEROIDE
        // ========================================================

        StartCoroutine(
            DesaparecerAsteroide(
                asteroide
            )
        );


        // ========================================================
        // ESPERAR
        // ========================================================

        yield return new WaitForSeconds(
            duracionExplosion
        );


        // ========================================================
        // 🎮 CARGAR NIVEL
        // ========================================================

        CargarEscena();
    }


    // ============================================================
    // 💥 CREAR EXPLOSIÓN
    // ============================================================

    private void CrearExplosion(
        Vector3 posicion,
        Color color
    )
    {
        // ========================================================
        // FLASH
        // ========================================================

        GameObject flash =
            GameObject.CreatePrimitive(
                PrimitiveType.Sphere
            );


        flash.name =
            "FlashExplosionNivel";


        flash.transform.position =
            posicion;


        flash.transform.localScale =
            Vector3.one * 0.15f;


        Renderer rendererFlash =
            flash.GetComponent<Renderer>();


        Material materialFlash =
            CrearMaterialEmisivo(
                Color.white,
                brilloExplosion * 2f
            );


        rendererFlash.material =
            materialFlash;


        Collider colliderFlash =
            flash.GetComponent<Collider>();


        if (colliderFlash != null)
            colliderFlash.enabled = false;


        StartCoroutine(
            AnimarFlashExplosion(
                flash
            )
        );


        // ========================================================
        // FRAGMENTOS
        // ========================================================

        for (
            int i = 0;
            i < cantidadFragmentos;
            i++
        )
        {
            GameObject fragmento =
                GameObject.CreatePrimitive(
                    PrimitiveType.Sphere
                );


            fragmento.name =
                "FragmentoNivel_" + i;


            fragmento.transform.position =
                posicion;


            // Tamaño aleatorio

            float tamaño =
                Random.Range(
                    tamañoFragmento * 0.5f,
                    tamañoFragmento * 1.8f
                );


            fragmento.transform.localScale =
                Vector3.one *
                tamaño;


            Renderer renderer =
                fragmento.GetComponent<Renderer>();


            renderer.material =
                CrearMaterialEmisivo(
                    color,
                    brilloExplosion
                );


            Collider collider =
                fragmento.GetComponent<Collider>();


            if (collider != null)
                collider.enabled = false;


            Vector3 direccion =
                Random.onUnitSphere;


            StartCoroutine(
                MoverFragmento(
                    fragmento,
                    direccion
                )
            );
        }
    }


    // ============================================================
    // ✨ ANIMAR FLASH
    // ============================================================

    private IEnumerator AnimarFlashExplosion(
        GameObject flash
    )
    {
        float tiempo = 0f;


        float duracion =
            duracionExplosion *
            0.5f;


        while (tiempo < duracion)
        {
            tiempo +=
                Time.deltaTime;


            float p =
                Mathf.Clamp01(
                    tiempo /
                    duracion
                );


            float escala =
                Mathf.Lerp(
                    0.15f,
                    3.5f,
                    Mathf.Sin(
                        p *
                        Mathf.PI *
                        0.5f
                    )
                );


            flash.transform.localScale =
                Vector3.one *
                escala;


            yield return null;
        }


        Destroy(flash);
    }


    // ============================================================
    // 💥 MOVER FRAGMENTO
    // ============================================================

    private IEnumerator MoverFragmento(
        GameObject fragmento,
        Vector3 direccion
    )
    {
        float tiempo = 0f;


        float duracion =
            Random.Range(
                0.35f,
                0.65f
            );


        Vector3 inicio =
            fragmento
                .transform
                .position;


        float distancia =
            Random.Range(
                distanciaExplosion * 0.5f,
                distanciaExplosion
            );


        Vector3 final =
            inicio +
            direccion *
            distancia;


        Vector3 escalaInicial =
            fragmento
                .transform
                .localScale;


        while (tiempo < duracion)
        {
            tiempo +=
                Time.deltaTime;


            float p =
                Mathf.Clamp01(
                    tiempo /
                    duracion
                );


            float movimiento =
                1f -
                Mathf.Pow(
                    1f - p,
                    3f
                );


            fragmento
                .transform
                .position =
                Vector3.Lerp(
                    inicio,
                    final,
                    movimiento
                );


            float desaparecer =
                Mathf.SmoothStep(
                    0f,
                    1f,
                    p
                );


            fragmento
                .transform
                .localScale =
                escalaInicial *
                (1f - desaparecer);


            fragmento
                .transform
                .Rotate(
                    Random.insideUnitSphere *
                    600f *
                    Time.deltaTime,
                    Space.Self
                );


            yield return null;
        }


        Destroy(fragmento);
    }


    // ============================================================
    // 💡 MATERIAL EMISIVO
    // ============================================================

    private Material CrearMaterialEmisivo(
        Color color,
        float intensidad
    )
    {
        Shader shader =
            Shader.Find(
                "Universal Render Pipeline/Unlit"
            );


        if (shader == null)
        {
            shader =
                Shader.Find(
                    "Unlit/Color"
                );
        }


        Material material =
            new Material(shader);


        material.color =
            color;


        if (
            material.HasProperty(
                "_BaseColor"
            )
        )
        {
            material.SetColor(
                "_BaseColor",
                color
            );
        }


        if (
            material.HasProperty(
                "_EmissionColor"
            )
        )
        {
            material.EnableKeyword(
                "_EMISSION"
            );


            material.SetColor(
                "_EmissionColor",
                color *
                intensidad
            );
        }


        return material;
    }


    // ============================================================
    // ☄️ DESAPARECER ASTEROIDE
    // ============================================================

    private IEnumerator DesaparecerAsteroide(
        GameObject asteroide
    )
    {
        Vector3 escalaInicial =
            asteroide
                .transform
                .localScale;


        float tiempo = 0f;


        float duracion =
            duracionExplosion *
            0.45f;


        while (tiempo < duracion)
        {
            tiempo +=
                Time.deltaTime;


            float p =
                Mathf.Clamp01(
                    tiempo /
                    duracion
                );


            float escala =
                Mathf.Lerp(
                    1f,
                    0f,
                    p
                );


            asteroide
                .transform
                .localScale =
                escalaInicial *
                escala;


            yield return null;
        }


        asteroide.SetActive(false);
    }


    // ============================================================
    // 🎮 CARGAR ESCENA
    // ============================================================

    private void CargarEscena()
    {
        string escena = "";


        switch (nivelActual)
        {
            case 0:

                escena =
                    escenaFacil;

                break;


            case 1:

                escena =
                    escenaMedio;

                break;


            case 2:

                escena =
                    escenaDificil;

                break;
        }


        if (
            string.IsNullOrEmpty(
                escena
            )
        )
        {
            Debug.LogWarning(
                "No hay escena asignada para este nivel."
            );

            return;
        }


        SceneManager.LoadScene(
            escena
        );
    }
}