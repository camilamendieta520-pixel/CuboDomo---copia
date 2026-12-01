using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class AsteroidesOrbitando : MonoBehaviour
{
    // ============================================================
    // ☄️ ASTEROIDES
    // ============================================================

    [Header("☄️ ASTEROIDES")]
    public GameObject asteroide1;
    public GameObject asteroide2;
    public GameObject asteroide3;
    public GameObject asteroide4;


    // ============================================================
    // 🌌 CENTRO / DOMO
    // ============================================================

    [Header("🌌 CENTRO / DOMO")]
    public Transform domo;
    public float alturaCentroDomo = 0f;


    // ============================================================
    // 🌀 ÓRBITAS
    // ============================================================

    [Header("🌀 ÓRBITAS 3D")]

    public float radio = 13f;
    public float velocidad = 20f;
    public float tiempoOrbita = 10f;
    public float diferenciaRadio = 1.5f;
    public float movimientoVertical = 4.5f;
    public float movimientoProfundidad = 2.8f;
    public float variacionVelocidad = 0.08f;
    public float suavidadOrbita = 2.5f;


    [Header("🌀 ÓRBITAS ELÍPTICAS")]

    [Range(0.4f, 1f)]
    public float factorEliptico = 0.72f;

    public float inclinacionOrbital = 25f;
    public float bamboleoOrbital = 0.8f;


    // ============================================================
    // 🌐 ÓRBITA SOBRE DOMO
    // ============================================================

    [Header("🌐 ÓRBITA REAL SOBRE TODO EL DOMO")]

    [Range(0.65f, 0.98f)]
    public float radioOrbitaDomo = 0.90f;

    [Range(2f, 60f)]
    public float anguloMinimoDomo = 12f;

    [Range(30f, 89f)]
    public float anguloMaximoDomo = 84f;

    public float velocidadLatitudDomo = 0.55f;
    public float desfaseLatitudDomo = 1.15f;


    // ============================================================
    // 🚀 ACELERACIÓN FINAL
    // ============================================================

    [Header("🚀 ACELERACIÓN HACIA EL CHOQUE")]

    public float tiempoConvergencia = 4.0f;
    public float multiplicadorVelocidadFinal = 2.4f;
    public float curvaAceleracion = 3.2f;

    [Range(0f, 1f)]
    public float conservacionTrayectoria = 0.25f;


    // ============================================================
    // 💥 CHOQUE
    // ============================================================

    [Header("💥 CHOQUE")]

    public float tiempoLlegadaCentro = 1.35f;
    public Vector3 offsetPuntoChoque = Vector3.zero;


    // ============================================================
    // 💥 EXPLOSIÓN
    // ============================================================

    [Header("💥 EXPLOSIÓN")]

    public float tamañoFlash = 4.8f;
    public float duracionFlash = 0.30f;

    public int cantidadFragmentos = 28;
    public int cantidadFragmentosPequenos = 24;

    public float distanciaFragmentos = 8f;
    public float distanciaFragmentosPequenos = 5f;

    public float tamañoFragmento = 0.28f;
    public float tamañoFragmentoPequeno = 0.11f;


    // ============================================================
    // ⭕ ONDA
    // ============================================================

    [Header("⭕ ONDA FINAL DEL DOMO")]

    public float radioDomo = 18f;

    [Range(45f, 90f)]
    public float anguloMaximo = 90f;

    public float duracionOnda = 3f;
    public float anchoOnda = 0.22f;

    [Range(8, 40)]
    public int cantidadAnillosOnda = 18;

    [Range(32, 160)]
    public int segmentosOnda = 96;

    public Color colorOnda = new Color(
        0.02f,
        0.85f,
        1f,
        1f
    );

    public float intensidadBrilloOnda = 8f;
    public float multiplicadorGrosorOnda = 1.8f;
    public float desaparicionOnda = 0.5f;


    // ============================================================
    // ⭐ ESTRELLAS
    // ============================================================

    [Header("⭐ ESTRELLAS DEL DOMO")]

    public int cantidadEstrellas = 180;

    public float radioEstrellas = 17.5f;
    public float velocidadEstrellas = 0.025f;
    public float movimientoEstrellas = 0.12f;

    public float tamañoEstrellaMin = 0.018f;
    public float tamañoEstrellaMax = 0.055f;

    public float variacionEstrellas = 0.35f;


    // ============================================================
    // 🔊 AUDIO
    // ============================================================

    [Header("🔊 AUDIO")]
    public AudioSource audioExplosion;


    // ============================================================
    // 🎬 ESCENA FINAL
    // ============================================================

    [Header("🎬 ESCENA FINAL")]

    public string escenaSiguiente = "NivelFinal";
    public float tiempoAntesDeCambiar = 0f;


    // ============================================================
    // VARIABLES
    // ============================================================

    private Transform[] asteroides;

    private float[] fases =
    {
        0f,
        90f,
        180f,
        270f
    };

// ============================================================
    // CHOQUE
    // ============================================================

    private Vector3[] posicionesChoque;
    private Vector3[] posicionesOrbitales;
    private Vector3[] velocidadesChoque;
    private Vector3[] escalasOriginales;
    private Vector3[] centrosVisualesLocales;
    private GameObject[][] restosAsteroides;
    private Material[] materialesAsteroides;
    private float tiempoInicioConvergenciaOrbital;

    private Vector3 centro;
    private Vector3 puntoChoque;

    private float tiempo;

    private bool chocando;
    private bool explotando;


    // ============================================================
    // ESTRELLAS
    // ============================================================

    private GameObject[] estrellas;

    private Vector3[] posicionesEstrellas;
    private Vector3[] direccionesEstrellas;

    private float[] velocidadesEstrellasArray;
    private float[] fasesEstrellas;
    private float[] amplitudesEstrellas;


    // ============================================================
    // EFECTOS
    // ============================================================

    private GameObject flash;
    private ParticleSystem fuegoExplosion;
    private ParticleSystem chispasExplosion;
    private ParticleSystem humoExplosion;

    private GameObject onda;

    private GameObject[][] anillosOnda;

    private Material materialOnda;


    // ============================================================
    // FRAGMENTOS
    // ============================================================

    private GameObject[] fragmentos;
    private Vector3[] direccionesFragmentos;
    private float[] distanciasFragmentos;
    private float[] duracionesFragmentos;

    private GameObject[] fragmentosPequenos;
    private Vector3[] direccionesPequenos;
    private float[] distanciasPequenos;
    private float[] duracionesPequenos;


    // ============================================================
    // MATERIAL SEGURO PARA BUILD
    // ============================================================

    private Material materialBaseBuild;

    private int layerEfectos;


    // ============================================================
    // START
    // ============================================================

    private void Start()
    {
        asteroides = new Transform[4];

        asteroides[0] =
            asteroide1 != null
            ? asteroide1.transform
            : null;

        asteroides[1] =
            asteroide2 != null
            ? asteroide2.transform
            : null;

        asteroides[2] =
            asteroide3 != null
            ? asteroide3.transform
            : null;

        asteroides[3] =
            asteroide4 != null
            ? asteroide4.transform
            : null;


        posicionesChoque = new Vector3[4];
        posicionesOrbitales = new Vector3[4];
        velocidadesChoque = new Vector3[4];
        escalasOriginales = new Vector3[4];
        centrosVisualesLocales = new Vector3[4];
        restosAsteroides = new GameObject[4][];
        materialesAsteroides = new Material[4];


        // ========================================================
        // CENTRO
        // ========================================================

        centro =
            domo != null
            ? domo.position +
              domo.up * alturaCentroDomo
            : transform.position;


        puntoChoque =
            centro +
            offsetPuntoChoque;


        tiempo = 0f;
        chocando = false;
        explotando = false;

        for (int i = 0; i < 4; i++)
        {
            if (asteroides[i] == null)
                Debug.LogError("Asteroide " + (i + 1) + " no está asignado en el Inspector.");
            for (int j = i + 1; j < 4; j++)
            {
                if (asteroides[i] != null && asteroides[i] == asteroides[j])
                    Debug.LogError("Asteroide repetido en las posiciones " + (i + 1) + " y " + (j + 1) + " del Inspector.");
            }
        }


        // ========================================================
        // PREPARAR MATERIAL DEL BUILD
        // ========================================================

        PrepararMaterialBase();


        // ========================================================
        // ACTIVAR ASTEROIDES
        // ========================================================

        for (int i = 0; i < 4; i++)
        {
            if (asteroides[i] == null)
                continue;

            GameObject objeto =
                asteroides[i].gameObject;

            objeto.SetActive(true);

            escalasOriginales[i] =
                asteroides[i].localScale;

            PrepararRendererAsteroide(objeto);
            centrosVisualesLocales[i] = CalcularCentroVisualLocal(asteroides[i]);
            Renderer rendererAsteroide = asteroides[i].GetComponentInChildren<Renderer>();
            if (rendererAsteroide != null && rendererAsteroide.sharedMaterial != null)
                materialesAsteroides[i] = rendererAsteroide.sharedMaterial;
            CrearRestosAsteroide(i);
        }


        // ========================================================
        // CREAR EFECTOS
        // ========================================================

        CrearFlash();
        CrearSistemasExplosion();

        CrearFragmentosPool();

        CrearFragmentosPequenosPool();

        CrearOnda();

        CrearEstrellas();


        // ========================================================
        // COLOCAR ASTEROIDES
        // ========================================================

        InicializarOrbitas();


        Debug.Log(
            "☄️ AsteroidesOrbitando iniciado correctamente."
        );
    }


    // ============================================================
    // MATERIAL BASE
    // ============================================================

    private void PrepararMaterialBase()
    {
        materialBaseBuild = null;

        // Buscar primero en asteroide 1
        if (asteroide1 != null)
        {
            Renderer renderer =
                asteroide1.GetComponentInChildren<Renderer>();

            if (renderer != null &&
                renderer.sharedMaterial != null)
            {
                materialBaseBuild =
                    renderer.sharedMaterial;

                layerEfectos =
                    asteroide1.layer;

                return;
            }
        }


        // Buscar en asteroide 2
        if (asteroide2 != null)
        {
            Renderer renderer =
                asteroide2.GetComponentInChildren<Renderer>();

            if (renderer != null &&
                renderer.sharedMaterial != null)
            {
                materialBaseBuild =
                    renderer.sharedMaterial;

                layerEfectos =
                    asteroide2.layer;

                return;
            }
        }


        // Último recurso: material del propio objeto
        Renderer propio =
            GetComponentInChildren<Renderer>();

        if (propio != null &&
            propio.sharedMaterial != null)
        {
            materialBaseBuild =
                propio.sharedMaterial;

            layerEfectos =
                gameObject.layer;
        }


        if (materialBaseBuild == null)
        {
            Debug.LogError(
                "❌ NO SE ENCONTRÓ MATERIAL BASE. " +
                "Asigna un material a uno de los asteroides."
            );
        }
    }


    // ============================================================
    // PREPARAR RENDERER
    // ============================================================

    private void PrepararRendererAsteroide(
        GameObject objeto
    )
    {
        if (objeto == null)
            return;


        Renderer[] renderers =
            objeto.GetComponentsInChildren<Renderer>(
                true
            );


        foreach (Renderer renderer in renderers)
        {
            renderer.enabled = true;

            renderer.forceRenderingOff = false;
        }
    }


    // ============================================================
    // MATERIAL INDEPENDIENTE PARA EFECTOS
    // ============================================================

    private Material CrearMaterialEfecto(
        Color color,
        float emission
    )
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");

        if (shader == null)
            shader = Shader.Find("Unlit/Color");

        if (shader == null)
            shader = Shader.Find("Sprites/Default");

        if (shader == null)
        {
            Debug.LogError(
                "❌ No se encontró un shader Unlit para los efectos."
            );
            return null;
        }

        Material material = new Material(shader);
        material.name = "MATERIAL_EFECTO_BLANCO";

        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", color);

        if (material.HasProperty("_Color"))
            material.SetColor("_Color", color);

        if (material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor(
                "_EmissionColor",
                color * emission
            );
        }

        material.color = color;

        return material;
    }


    // ============================================================
    // CREAR MATERIAL SEGURO
    // ============================================================

    private Material CrearMaterialSeguro(
        Color color,
        float emission
    )
    {
        if (materialBaseBuild == null)
        {
            Debug.LogError(
                "❌ No existe material base para crear efectos."
            );

            return null;
        }


        Material material =
            new Material(materialBaseBuild);


        material.name =
            "RuntimeBuildMaterial";


        if (material.HasProperty("_BaseColor"))
        {
            material.SetColor(
                "_BaseColor",
                color
            );
        }


        if (material.HasProperty("_Color"))
        {
            material.SetColor(
                "_Color",
                color
            );
        }


        if (material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword(
                "_EMISSION"
            );

            material.SetColor(
                "_EmissionColor",
                color * emission
            );
        }


        material.color = color;


        return material;
    }


    // ============================================================
    // ASIGNAR CAPA
    // ============================================================

    private void PrepararObjetoEfecto(
        GameObject objeto
    )
    {
        if (objeto == null)
            return;


        objeto.layer =
            layerEfectos;


        Renderer renderer =
            objeto.GetComponent<Renderer>();


        if (renderer != null)
        {
            renderer.enabled = true;
            renderer.forceRenderingOff = false;
        }
    }



    // ============================================================
    // CENTRO VISUAL REAL DE CADA ASTEROIDE
    // Evita que un pivote desplazado deje la malla lejos del impacto.
    // ============================================================

    private Vector3 CalcularCentroVisualLocal(Transform asteroide)
    {
        if (asteroide == null)
            return Vector3.zero;

        Renderer[] renderers = asteroide.GetComponentsInChildren<Renderer>(true);
        Bounds bounds = new Bounds(asteroide.position, Vector3.zero);
        bool encontroRenderer = false;

        foreach (Renderer r in renderers)
        {
            if (r == null || !r.enabled)
                continue;

            if (!encontroRenderer)
            {
                bounds = r.bounds;
                encontroRenderer = true;
            }
            else
            {
                bounds.Encapsulate(r.bounds);
            }
        }

        return encontroRenderer
            ? asteroide.InverseTransformPoint(bounds.center)
            : Vector3.zero;
    }

    private void ColocarCentroVisual(int indice, Vector3 centroDeseado)
    {
        if (asteroides == null || indice < 0 || indice >= asteroides.Length)
            return;

        Transform asteroide = asteroides[indice];
        if (asteroide == null)
            return;

        Vector3 desplazamientoPivote = asteroide.TransformVector(centrosVisualesLocales[indice]);
        asteroide.position = centroDeseado - desplazamientoPivote;
    }

    // ============================================================
    // SISTEMAS DE PARTÍCULAS PARA UNA EXPLOSIÓN EN CAPAS
    // ============================================================

    private Material CrearMaterialParticulas()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null)
            shader = Shader.Find("Particles/Standard Unlit");
        if (shader == null)
            shader = Shader.Find("Legacy Shaders/Particles/Alpha Blended");
        if (shader == null)
            shader = Shader.Find("Sprites/Default");

        if (shader == null)
            return null;

        Material mat = new Material(shader);
        mat.name = "Material_Explosion_Particulas";
        return mat;
    }

    private Gradient CrearGradienteExplosion(Color inicio, Color medio, Color final)
    {
        Gradient gradiente = new Gradient();
        gradiente.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(inicio, 0f),
                new GradientColorKey(medio, 0.28f),
                new GradientColorKey(final, 1f)
            },
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(0.85f, 0.35f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        return gradiente;
    }

    private ParticleSystem CrearSistemaParticulas(
        string nombre,
        int maximo,
        float vidaMin,
        float vidaMax,
        float velocidadMin,
        float velocidadMax,
        float tamanoMin,
        float tamanoMax,
        Gradient gradiente,
        float gravedad,
        bool ruido,
        bool expandir
    )
    {
        GameObject objeto = new GameObject(nombre);
        objeto.transform.SetParent(transform, false);
        objeto.transform.position = puntoChoque;

        ParticleSystem sistema = objeto.AddComponent<ParticleSystem>();
        var main = sistema.main;
        main.playOnAwake = false;
        main.loop = false;
        main.duration = 1f;
        main.maxParticles = maximo;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startLifetime = new ParticleSystem.MinMaxCurve(vidaMin, vidaMax);
        main.startSpeed = new ParticleSystem.MinMaxCurve(velocidadMin, velocidadMax);
        main.startSize = new ParticleSystem.MinMaxCurve(tamanoMin, tamanoMax);
        main.startColor = Color.white;
        main.gravityModifier = gravedad;
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.stopAction = ParticleSystemStopAction.None;

        var emission = sistema.emission;
        emission.enabled = true;
        emission.rateOverTime = 0f;
        emission.SetBursts(new ParticleSystem.Burst[]
        {
            new ParticleSystem.Burst(0f, (short)maximo)
        });

        var shape = sistema.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.28f;
        shape.radiusThickness = 1f;

        var colorLifetime = sistema.colorOverLifetime;
        colorLifetime.enabled = true;
        colorLifetime.color = new ParticleSystem.MinMaxGradient(gradiente);

        var sizeLifetime = sistema.sizeOverLifetime;
        sizeLifetime.enabled = true;
        AnimationCurve curvaTamano = expandir
            ? new AnimationCurve(
                new Keyframe(0f, 0.35f),
                new Keyframe(0.35f, 1.15f),
                new Keyframe(1f, 1.5f))
            : new AnimationCurve(
                new Keyframe(0f, 1f),
                new Keyframe(0.72f, 0.7f),
                new Keyframe(1f, 0f));
        sizeLifetime.size = new ParticleSystem.MinMaxCurve(1f, curvaTamano);

        if (ruido)
        {
            var noise = sistema.noise;
            noise.enabled = true;
            noise.strength = 0.7f;
            noise.frequency = 0.35f;
            noise.scrollSpeed = 0.25f;
        }

        ParticleSystemRenderer particleRenderer = objeto.GetComponent<ParticleSystemRenderer>();
        particleRenderer.renderMode = ParticleSystemRenderMode.Billboard;
        Material material = CrearMaterialParticulas();
        if (material != null)
            particleRenderer.material = material;

        objeto.SetActive(false);
        return sistema;
    }

    private void CrearSistemasExplosion()
    {
        Gradient fuego = CrearGradienteExplosion(
            new Color(1f, 1f, 0.88f, 1f),
            new Color(1f, 0.42f, 0.04f, 1f),
            new Color(0.45f, 0.035f, 0.008f, 1f)
        );

        Gradient chispas = CrearGradienteExplosion(
            new Color(1f, 1f, 0.95f, 1f),
            new Color(1f, 0.72f, 0.12f, 1f),
            new Color(1f, 0.12f, 0.015f, 1f)
        );

        Gradient humo = CrearGradienteExplosion(
            new Color(0.22f, 0.20f, 0.19f, 0.72f),
            new Color(0.12f, 0.12f, 0.13f, 0.48f),
            new Color(0.035f, 0.04f, 0.05f, 0f)
        );

        fuegoExplosion = CrearSistemaParticulas(
            "Explosion_Fuego",
            150, 0.45f, 0.9f, 4f, 10f, 0.22f, 0.62f,
            fuego, -0.15f, true, false
        );

        chispasExplosion = CrearSistemaParticulas(
            "Explosion_Chispas",
            110, 0.65f, 1.65f, 8f, 19f, 0.035f, 0.13f,
            chispas, 0.25f, true, false
        );

        humoExplosion = CrearSistemaParticulas(
            "Explosion_Humo",
            55, 1.2f, 2.4f, 0.8f, 3.2f, 0.35f, 0.9f,
            humo, -0.12f, true, true
        );
    }

    private void LanzarSistemaExplosion(ParticleSystem sistema)
    {
        if (sistema == null)
            return;

        sistema.transform.position = puntoChoque;
        sistema.gameObject.SetActive(true);
        sistema.Clear(true);
        sistema.Play(true);
    }


    // ============================================================
    // FRAGMENTACIÓN INDIVIDUAL DE LOS CUATRO ASTEROIDES
    // Cada modelo genera sus propios restos usando su material.
    // ============================================================

    private void CrearRestosAsteroide(int indice)
    {
        const int cantidadRestos = 9;
        restosAsteroides[indice] = new GameObject[cantidadRestos];

        for (int j = 0; j < cantidadRestos; j++)
        {
            GameObject resto = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            resto.name = "Resto_Asteroide_" + (indice + 1) + "_" + j;
            resto.layer = layerEfectos;

            Collider col = resto.GetComponent<Collider>();
            if (col != null)
                Destroy(col);

            Renderer rend = resto.GetComponent<Renderer>();
            if (rend != null && materialesAsteroides[indice] != null)
                rend.sharedMaterial = materialesAsteroides[indice];

            resto.transform.localScale = Vector3.zero;
            resto.SetActive(false);
            restosAsteroides[indice][j] = resto;
        }
    }

    private void RomperAsteroide(int indice, Vector3 centroVisual)
    {
        if (restosAsteroides == null ||
            indice < 0 ||
            indice >= restosAsteroides.Length ||
            restosAsteroides[indice] == null)
            return;

        for (int j = 0; j < restosAsteroides[indice].Length; j++)
        {
            GameObject resto = restosAsteroides[indice][j];
            if (resto == null)
                continue;

            Vector3 direccion = Random.onUnitSphere;
            direccion = (direccion + Vector3.up * Random.Range(0.15f, 0.65f)).normalized;

            float escala = Random.Range(0.10f, 0.28f);
            resto.transform.position = centroVisual + Random.insideUnitSphere * 0.18f;
            resto.transform.rotation = Random.rotation;
            resto.transform.localScale = new Vector3(
                escala * Random.Range(0.65f, 1.35f),
                escala * Random.Range(0.55f, 1.15f),
                escala * Random.Range(0.65f, 1.35f)
            );
            resto.SetActive(true);

            StartCoroutine(AnimarRestoAsteroide(
                resto,
                direccion,
                Random.Range(2.8f, 6.5f),
                Random.Range(0.65f, 1.25f)
            ));
        }
    }

    private IEnumerator AnimarRestoAsteroide(
        GameObject resto,
        Vector3 direccion,
        float velocidadInicial,
        float duracion
    )
    {
        if (resto == null)
            yield break;

        Vector3 velocidadResto = direccion * velocidadInicial;
        velocidadResto += Vector3.up * Random.Range(0.8f, 2.4f);

        float tiempoResto = 0f;
        Vector3 escalaInicial = resto.transform.localScale;
        float giro = Random.Range(180f, 720f);

        while (tiempoResto < duracion && resto != null)
        {
            float dt = Time.deltaTime;
            tiempoResto += dt;

            velocidadResto += Vector3.down * (2.2f * dt);
            resto.transform.position += velocidadResto * dt;
            resto.transform.Rotate(
                new Vector3(1f, 0.7f, 0.4f) * giro * dt,
                Space.Self
            );

            float p = Mathf.Clamp01(tiempoResto / duracion);
            float desaparicion = Mathf.SmoothStep(0.55f, 1f, p);
            resto.transform.localScale = Vector3.Lerp(
                escalaInicial,
                Vector3.zero,
                desaparicion
            );

            yield return null;
        }

        if (resto != null)
            resto.SetActive(false);
    }

    // ============================================================
    // UPDATE
    // ============================================================

    private void Update()
    {
        AnimarEstrellas();


        if (explotando)
            return;


        if (chocando)
        {
            IrAlCentro();
        }
        else
        {
            Orbitar();
        }
    }


    // ============================================================
    // VECTOR DOMO
    // ============================================================

    private Vector3 CalcularVectorDomo(
        Vector3 vectorLocal
    )
    {
        Vector3 ejeX =
            domo != null
            ? domo.right.normalized
            : Vector3.right;

        Vector3 ejeY =
            domo != null
            ? domo.up.normalized
            : Vector3.up;

        Vector3 ejeZ =
            domo != null
            ? domo.forward.normalized
            : Vector3.forward;


        return
            ejeX * vectorLocal.x +
            ejeY * vectorLocal.y +
            ejeZ * vectorLocal.z;
    }


    // ============================================================
    // ☄️ ÓRBITA INICIAL
    // ============================================================

    private void InicializarOrbitas()
    {
        tiempo = 0f;


        for (int i = 0; i < 4; i++)
        {
            if (asteroides[i] == null)
                continue;


            Vector3 posicion =
                CalcularPosicionOrbital(
                    i,
                    0f
                );


            posicionesOrbitales[i] =
                posicion;

            posicionesChoque[i] =
                posicion;


            ColocarCentroVisual(i, posicion);


            asteroides[i].localScale =
                escalasOriginales[i];


            asteroides[i]
                .gameObject
                .SetActive(true);


            PrepararRendererAsteroide(
                asteroides[i].gameObject
            );
        }
    }


    // ============================================================
    // ☄️ CALCULAR POSICIÓN
    // ============================================================

    private Vector3 CalcularPosicionOrbital(
        int i,
        float tiempoActual
    )
    {
        Vector3 ejeX =
            domo != null
            ? domo.right.normalized
            : Vector3.right;

        Vector3 ejeY =
            domo != null
            ? domo.up.normalized
            : Vector3.up;

        Vector3 ejeZ =
            domo != null
            ? domo.forward.normalized
            : Vector3.forward;

        // Cada asteroide recorre una franja distinta de la superficie.
        // El ángulo se mide desde el eje superior del domo: al mantenerlo
        // lejos de 0 grados evitamos que los asteroides suban al cenit.
        float[] angulosBase = { 48f, 60f, 72f, 82f };
        float[] amplitudesAltura = { 7f, 9f, 6f, 4f };
        float[] fasesAltura = { 0.4f, 2.1f, 4.3f, 5.6f };

        // Radios ligeramente diferentes para que no compartan una misma
        // línea sobre la cúpula.
        float[] multiplicadoresRadio = { 0.94f, 0.86f, 0.99f, 0.91f };

        // Todos completan al menos una vuelta, pero a ritmos distintos.
        float[] multiplicadoresVelocidad = { 1.00f, 1.17f, 1.31f, 1.08f };

        float duracionOrbita = Mathf.Max(0.1f, tiempoOrbita);
        float velocidadMinimaVuelta = 360f / duracionOrbita;
        float velocidadBaseOrbital = Mathf.Max(velocidad, velocidadMinimaVuelta);

        float velocidadIndividual =
            velocidadBaseOrbital * multiplicadoresVelocidad[i];

        // Movimiento alrededor de todo el domo, con pequeñas irregularidades
        // para que las trayectorias no parezcan círculos perfectos.
        float longitudGrados =
            fases[i] +
            tiempoActual * velocidadIndividual +
            Mathf.Sin(tiempoActual * (0.63f + i * 0.09f) + i * 2.2f) *
            (7f + i * 1.8f) +
            Mathf.Sin(tiempoActual * 1.17f + i * 3.1f) * 3.5f;

        float longitud = longitudGrados * Mathf.Deg2Rad;

        // Cada uno oscila alrededor de una altura propia, sin pasar por el cenit.
        float anguloDomo =
            angulosBase[i] +
            Mathf.Sin(
                tiempoActual * (velocidadLatitudDomo + i * 0.11f) +
                fasesAltura[i]
            ) * amplitudesAltura[i] +
            Mathf.Sin(tiempoActual * 0.91f + i * 1.7f) * 2.5f;

        anguloDomo = Mathf.Clamp(anguloDomo, 40f, 88f);

        float anguloRad = anguloDomo * Mathf.Deg2Rad;

        float radioSuperficie =
            radioDomo *
            radioOrbitaDomo *
            multiplicadoresRadio[i];

        float horizontal = Mathf.Sin(anguloRad) * radioSuperficie;
        float vertical = Mathf.Cos(anguloRad) * radioSuperficie;

        Vector3 posicion =
            puntoChoque
            + ejeY * vertical
            + ejeX * (Mathf.Cos(longitud) * horizontal)
            + ejeZ * (Mathf.Sin(longitud) * horizontal);

        return posicion;
    }

    // ============================================================
    // ☄️ ORBITAR
    // ============================================================

    private void Orbitar()
    {
        tiempo += Time.deltaTime;

        for (int i = 0; i < 4; i++)
        {
            if (asteroides[i] == null)
                continue;

            Vector3 posicionDeseada =
                CalcularPosicionOrbital(i, tiempo);

            posicionesOrbitales[i] = posicionDeseada;
            ColocarCentroVisual(i, posicionDeseada);

            // Rotación propia de cada asteroide mientras orbita.
            asteroides[i].Rotate(
                new Vector3(
                    18f + i * 7f,
                    32f + i * 11f,
                    14f + i * 5f
                ) * Time.deltaTime,
                Space.Self
            );

            asteroides[i].localScale = escalasOriginales[i];
        }

        if (tiempo >= tiempoOrbita)
        {
            // Guardar el punto de salida de cada órbita.
            // Los cuatro comienzan la espiral desde su posición real.
            for (int i = 0; i < 4; i++)
            {
                if (asteroides[i] == null)
                    continue;

                posicionesChoque[i] = asteroides[i].position;

                velocidadesChoque[i] =
                    (puntoChoque - asteroides[i].position).normalized;
            }

            tiempoInicioConvergenciaOrbital = tiempo;
            tiempo = 0f;
            chocando = true;
        }
    }


    // ============================================================
    // 💥 IR AL CENTRO
    // ============================================================

    private void IrAlCentro()
    {
        tiempo += Time.deltaTime;

        // Duración de la espiral hacia el impacto.
        // La velocidad angular sigue usando el valor "velocidad" del Inspector.
        float duracionConvergencia = Mathf.Max(0.1f, tiempoConvergencia);
        float progreso = Mathf.Clamp01(tiempo / duracionConvergencia);

        // La espiral conserva buena parte de su radio durante el acercamiento.
        // En el tramo final acelera con fuerza para que los cuatro asteroides
        // se encuentren casi al mismo tiempo y el choque se lea como un impacto.
        float avanceImpacto = Mathf.Pow(progreso, 3.5f);
        float contraccion = 1f - avanceImpacto;

        // La órbita continúa avanzando con la misma velocidad angular.
        // No se cambia velocidad ni se calcula un rumbo nuevo a mitad del trayecto.
        float tiempoOrbital = tiempoInicioConvergenciaOrbital + tiempo;

        for (int i = 0; i < 4; i++)
        {
            if (asteroides[i] == null)
                continue;

            Vector3 posicionOrbital =
                CalcularPosicionOrbital(i, tiempoOrbital);

            Vector3 desplazamientoDesdeCentro =
                posicionOrbital - puntoChoque;

            // Espiral hacia adentro: mantiene el movimiento orbital
            // mientras el radio se contrae de forma progresiva.
            ColocarCentroVisual(
                i,
                puntoChoque + desplazamientoDesdeCentro * contraccion
            );

            // Rotación propia constante, independiente de la trayectoria.
            asteroides[i].Rotate(
                new Vector3(
                    18f + i * 7f,
                    32f + i * 11f,
                    14f + i * 5f
                ) * Time.deltaTime,
                Space.Self
            );

            asteroides[i].localScale = escalasOriginales[i];
        }

        // Disparamos el impacto cuando ya están prácticamente juntos.
        // No esperamos a que los cuatro pivotes se conviertan literalmente en uno.
        if (progreso >= 0.985f)
        {
            bool estanLosCuatroAsignados = true;

            // Comprobamos que los cuatro objetos existen antes de disparar el impacto.
            for (int i = 0; i < 4; i++)
            {
                if (asteroides[i] == null)
                {
                    estanLosCuatroAsignados = false;
                    Debug.LogError("Falta asignar el Asteroide " + (i + 1) +
                                   " en el Inspector. No se lanzará una explosión incompleta.");
                }
            }

            if (!estanLosCuatroAsignados)
                return;

            // Cada asteroide se rompe desde donde realmente llegó.
            // Así los cuatro fragmentos nacen desde sus posiciones de impacto,
            // en vez de apilar los modelos en un único punto antes de explotar.
            Vector3[] centrosImpacto = new Vector3[4];
            Vector3 centroRealDelChoque = Vector3.zero;

            for (int i = 0; i < 4; i++)
            {
                asteroides[i].localScale = escalasOriginales[i];
                centrosImpacto[i] = asteroides[i].TransformPoint(
                    centrosVisualesLocales[i]
                );
                centroRealDelChoque += centrosImpacto[i];
            }

            // El centro de la explosión se calcula desde el punto medio real
            // entre los cuatro asteroides, no desde un offset lateral anterior.
            centroRealDelChoque /= 4f;
            puntoChoque = centroRealDelChoque;

            for (int i = 0; i < 4; i++)
                RomperAsteroide(i, centrosImpacto[i]);

            // Los modelos originales desaparecen justo cuando salen sus fragmentos.
            for (int i = 0; i < 4; i++)
                asteroides[i].gameObject.SetActive(false);

            chocando = false;
            explotando = true;
            tiempo = 0f;

            if (audioExplosion != null)
                audioExplosion.Play();

            CrearExplosion();
            StartCoroutine(AnimarOnda());
        }
    }

    // ============================================================
    // 💥 EXPLOSIÓN
    // ============================================================

    private void CrearExplosion()
    {
        if (flash != null)
        {
            flash.SetActive(true);

            // La esfera luminosa nace exactamente en el centro del impacto.
            flash.transform.position = puntoChoque;

            flash.transform.localScale =
                Vector3.one *
                0.08f;


            StartCoroutine(
                AnimarFlash()
            );
        }


        LanzarSistemaExplosion(fuegoExplosion);
        LanzarSistemaExplosion(chispasExplosion);
        LanzarSistemaExplosion(humoExplosion);

        ActivarFragmentos();
        ActivarFragmentosPequenos();
    }


    // ============================================================
    // ✨ FLASH
    // ============================================================

    private void CrearFlash()
    {
        flash =
            GameObject.CreatePrimitive(
                PrimitiveType.Sphere
            );


        flash.name =
            "FlashImpacto";


        PrepararObjetoEfecto(
            flash
        );


        Renderer renderer =
            flash.GetComponent<Renderer>();


        Material material =
            CrearMaterialEfecto(
                Color.white,
                4f
            );


        if (material != null)
        {
            renderer.sharedMaterial =
                material;
        }


        Collider collider =
            flash.GetComponent<Collider>();


        if (collider != null)
            collider.enabled = false;


        flash.SetActive(false);
    }


    // ============================================================
    // ✨ ANIMAR FLASH
    // ============================================================

    private IEnumerator AnimarFlash()
    {
        float t = 0f;


        while (t < duracionFlash)
        {
            t +=
                Time.deltaTime;


            float p =
                Mathf.Clamp01(
                    t /
                    duracionFlash
                );


            float expansion =
                Mathf.Sin(
                    p *
                    Mathf.PI *
                    0.9f
                );


            float escala =
                Mathf.Lerp(
                    0.08f,
                    tamañoFlash,
                    expansion
                );


            float intensidad =
                Mathf.Lerp(
                    1.7f,
                    0.05f,
                    p
                );


            flash.transform.localScale =
                Vector3.one *
                escala *
                intensidad;


            yield return null;
        }


        flash.SetActive(false);
    }


    // ============================================================
    // 💥 POOL GRANDES
    // ============================================================

    private void CrearFragmentosPool()
    {
        fragmentos =
            new GameObject[
                cantidadFragmentos
            ];

        direccionesFragmentos =
            new Vector3[
                cantidadFragmentos
            ];

        distanciasFragmentos =
            new float[
                cantidadFragmentos
            ];

        duracionesFragmentos =
            new float[
                cantidadFragmentos
            ];


        Material material =
            CrearMaterialEfecto(
                Color.white,
                3f
            );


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
                "FragmentoExplosion_" +
                i;


            PrepararObjetoEfecto(
                fragmento
            );


            Renderer renderer =
                fragmento.GetComponent<Renderer>();


            if (material != null)
            {
                renderer.sharedMaterial =
                    material;
            }


            Collider collider =
                fragmento.GetComponent<Collider>();


            if (collider != null)
                collider.enabled = false;


            fragmento.SetActive(false);


            fragmentos[i] =
                fragmento;
        }
    }


    // ============================================================
    // 💥 ACTIVAR GRANDES
    // ============================================================

    private void ActivarFragmentos()
    {
        if (fragmentos == null)
            return;


        for (
            int i = 0;
            i < fragmentos.Length;
            i++
        )
        {
            if (fragmentos[i] == null)
                continue;


            Vector3 direccion =
                Random.onUnitSphere;


            if (direccion.y < -0.35f)
            {
                direccion.y *= 0.3f;

                direccion.Normalize();
            }


            direccionesFragmentos[i] =
                direccion;


            distanciasFragmentos[i] =
                Random.Range(
                    distanciaFragmentos * 0.65f,
                    distanciaFragmentos * 1.25f
                );


            duracionesFragmentos[i] =
                Random.Range(
                    0.40f,
                    0.75f
                );


            fragmentos[i]
                .transform
                .position =
                puntoChoque;


            float escala =
                Random.Range(
                    tamañoFragmento * 0.5f,
                    tamañoFragmento * 1.8f
                );


            fragmentos[i]
                .transform
                .localScale =
                Vector3.one *
                escala;


            fragmentos[i]
                .transform
                .rotation =
                Random.rotation;


            fragmentos[i]
                .SetActive(true);


            StartCoroutine(
                MoverFragmentoPool(i)
            );
        }
    }


    // ============================================================
    // 💥 MOVER GRANDES
    // ============================================================

    private IEnumerator MoverFragmentoPool(
        int indice
    )
    {
        GameObject fragmento =
            fragmentos[indice];


        if (fragmento == null)
            yield break;


        Vector3 inicio =
            puntoChoque;


        Vector3 direccion =
            direccionesFragmentos[indice];


        Vector3 final =
            puntoChoque +
            direccion *
            distanciasFragmentos[indice];


        float duracion =
            duracionesFragmentos[indice];


        float escalaInicial =
            fragmento.transform
                .localScale.x;


        float t = 0f;


        Vector3 perpendicular =
            Vector3.Cross(
                direccion,
                Vector3.up
            );


        if (
            perpendicular.sqrMagnitude <
            0.01f
        )
        {
            perpendicular =
                Vector3.Cross(
                    direccion,
                    Vector3.right
                );
        }


        perpendicular.Normalize();


        float curvatura =
            Random.Range(
                -0.8f,
                0.8f
            );


        while (t < duracion)
        {
            t +=
                Time.deltaTime;


            float p =
                Mathf.Clamp01(
                    t /
                    duracion
                );


            float movimiento =
                1f -
                Mathf.Pow(
                    1f - p,
                    3.2f
                );


            Vector3 posicion =
                Vector3.Lerp(
                    inicio,
                    final,
                    movimiento
                );


            posicion +=
                perpendicular *
                Mathf.Sin(
                    p *
                    Mathf.PI
                ) *
                curvatura;


            fragmento
                .transform
                .position =
                posicion;


            float desaparicion =
                Mathf.SmoothStep(
                    0f,
                    1f,
                    Mathf.Clamp01(
                        (p - 0.45f) /
                        0.55f
                    )
                );


            float escala =
                Mathf.Lerp(
                    escalaInicial,
                    0f,
                    desaparicion
                );


            fragmento
                .transform
                .localScale =
                Vector3.one *
                escala;


            fragmento
                .transform
                .Rotate(
                    new Vector3(
                        1f,
                        0.7f,
                        1.3f
                    ) *
                    750f *
                    Time.deltaTime,
                    Space.Self
                );


            yield return null;
        }


        fragmento.SetActive(false);
    }


    // ============================================================
    // 💥 POOL PEQUEÑOS
    // ============================================================

    private void CrearFragmentosPequenosPool()
    {
        fragmentosPequenos =
            new GameObject[
                cantidadFragmentosPequenos
            ];

        direccionesPequenos =
            new Vector3[
                cantidadFragmentosPequenos
            ];

        distanciasPequenos =
            new float[
                cantidadFragmentosPequenos
            ];

        duracionesPequenos =
            new float[
                cantidadFragmentosPequenos
            ];


        Material material =
            CrearMaterialEfecto(
                Color.white,
                3.5f
            );


        for (
            int i = 0;
            i < cantidadFragmentosPequenos;
            i++
        )
        {
            GameObject fragmento =
                GameObject.CreatePrimitive(
                    PrimitiveType.Sphere
                );


            fragmento.name =
                "FragmentoPequeno_" +
                i;


            PrepararObjetoEfecto(
                fragmento
            );


            Renderer renderer =
                fragmento.GetComponent<Renderer>();


            if (material != null)
            {
                renderer.sharedMaterial =
                    material;
            }


            Collider collider =
                fragmento.GetComponent<Collider>();


            if (collider != null)
                collider.enabled = false;


            fragmento.SetActive(false);


            fragmentosPequenos[i] =
                fragmento;
        }
    }


    // ============================================================
    // 💥 ACTIVAR PEQUEÑOS
    // ============================================================

    private void ActivarFragmentosPequenos()
    {
        if (fragmentosPequenos == null)
            return;


        for (
            int i = 0;
            i < fragmentosPequenos.Length;
            i++
        )
        {
            if (fragmentosPequenos[i] == null)
                continue;


            Vector3 direccion =
                Random.onUnitSphere;


            direccionesPequenos[i] =
                direccion;


            distanciasPequenos[i] =
                Random.Range(
                    distanciaFragmentosPequenos * 0.5f,
                    distanciaFragmentosPequenos * 1.35f
                );


            duracionesPequenos[i] =
                Random.Range(
                    0.25f,
                    0.55f
                );


            fragmentosPequenos[i]
                .transform
                .position =
                puntoChoque;


            float escala =
                Random.Range(
                    tamañoFragmentoPequeno * 0.5f,
                    tamañoFragmentoPequeno * 1.7f
                );


            fragmentosPequenos[i]
                .transform
                .localScale =
                Vector3.one *
                escala;


            fragmentosPequenos[i]
                .transform
                .rotation =
                Random.rotation;


            fragmentosPequenos[i]
                .SetActive(true);


            StartCoroutine(
                MoverFragmentoPequeno(i)
            );
        }
    }


    // ============================================================
    // 💥 MOVER PEQUEÑOS
    // ============================================================

    private IEnumerator MoverFragmentoPequeno(
        int indice
    )
    {
        GameObject fragmento =
            fragmentosPequenos[indice];


        if (fragmento == null)
            yield break;


        Vector3 inicio =
            puntoChoque;


        Vector3 final =
            puntoChoque +
            direccionesPequenos[indice] *
            distanciasPequenos[indice];


        float duracion =
            duracionesPequenos[indice];


        float escalaInicial =
            fragmento.transform
                .localScale.x;


        float t = 0f;


        while (t < duracion)
        {
            t +=
                Time.deltaTime;


            float p =
                Mathf.Clamp01(
                    t /
                    duracion
                );


            float movimiento =
                1f -
                Mathf.Pow(
                    1f - p,
                    2.8f
                );


            fragmento
                .transform
                .position =
                Vector3.Lerp(
                    inicio,
                    final,
                    movimiento
                );


            float escala =
                Mathf.Lerp(
                    escalaInicial,
                    0f,
                    p
                );


            fragmento
                .transform
                .localScale =
                Vector3.one *
                escala;


            fragmento
                .transform
                .Rotate(
                    new Vector3(
                        2f,
                        1f,
                        2f
                    ) *
                    160f *
                    Time.deltaTime,
                    Space.Self
                );


            yield return null;
        }


        fragmento.SetActive(false);
    }


    // ============================================================
    // ⭕ CREAR ONDA
    // ============================================================

    private void CrearOnda()
    {
        onda =
            new GameObject(
                "OndaFinalDomo_COMPLETA"
            );


        onda.layer =
            layerEfectos;


        anillosOnda =
            new GameObject[
                cantidadAnillosOnda
            ][];


        materialOnda =
            CrearMaterialEfecto(
                Color.white,
                intensidadBrilloOnda
            );


        for (
            int anillo = 0;
            anillo < cantidadAnillosOnda;
            anillo++
        )
        {
            anillosOnda[anillo] =
                new GameObject[
                    segmentosOnda
                ];


            for (
                int i = 0;
                i < segmentosOnda;
                i++
            )
            {
                GameObject segmento =
                    GameObject.CreatePrimitive(
                        PrimitiveType.Cylinder
                    );


                segmento.name =
                    "OndaDomo_Anillo_" +
                    anillo +
                    "_Segmento_" +
                    i;


                PrepararObjetoEfecto(
                    segmento
                );


                Renderer renderer =
                    segmento.GetComponent<Renderer>();


                if (materialOnda != null)
                {
                    renderer.sharedMaterial =
                        materialOnda;
                }


                Collider collider =
                    segmento.GetComponent<Collider>();


                if (collider != null)
                    collider.enabled = false;


                segmento.SetActive(false);


                anillosOnda[anillo][i] =
                    segmento;
            }
        }


        onda.SetActive(false);
    }


    // ============================================================
    // ⭕ ANIMAR ONDA
    // ============================================================

    private IEnumerator AnimarOnda()
    {
        yield return new WaitForSeconds(
            0.05f
        );


        if (onda == null)
            yield break;


        onda.SetActive(true);


        float t = 0f;


        Vector3 ejeY =
            domo != null
            ? domo.up.normalized
            : Vector3.up;

        Vector3 ejeX =
            domo != null
            ? domo.right.normalized
            : Vector3.right;

        Vector3 ejeZ =
            domo != null
            ? domo.forward.normalized
            : Vector3.forward;


        while (
            t <
            duracionOnda
        )
        {
            t +=
                Time.deltaTime;


            float p =
                Mathf.Clamp01(
                    t /
                    duracionOnda
                );


            float progreso =
                Mathf.SmoothStep(
                    0f,
                    1f,
                    p
                );


            float anguloFrente =
                Mathf.Lerp(
                    0f,
                    anguloMaximo,
                    progreso
                );


            for (
                int anillo = 0;
                anillo < cantidadAnillosOnda;
                anillo++
            )
            {
                if (
                    anillosOnda[anillo] ==
                    null
                )
                {
                    continue;
                }


                float posicionAnillo =
                    (float)anillo /
                    Mathf.Max(
                        1,
                        cantidadAnillosOnda - 1
                    );


                float retraso =
                    0.10f *
                    posicionAnillo;


                float progresoAnillo =
                    Mathf.Clamp01(
                        progreso -
                        retraso
                    );


                float anguloAnillo =
                    Mathf.Lerp(
                        0f,
                        anguloMaximo,
                        progresoAnillo
                    );


                float anchoAngular =
                    anchoOnda *
                    3.5f;


                float desplazamiento =
                    (
                        posicionAnillo -
                        0.5f
                    ) *
                    anchoAngular;


                anguloAnillo +=
                    desplazamiento;


                anguloAnillo =
                    Mathf.Clamp(
                        anguloAnillo,
                        0.1f,
                        anguloMaximo
                    );


                float radianes =
                    anguloAnillo *
                    Mathf.Deg2Rad;


                float radioActual =
                    Mathf.Sin(
                        radianes
                    ) *
                    radioDomo;


                float altura =
                    Mathf.Cos(
                        radianes
                    ) *
                    radioDomo;


                bool visible =
                    progresoAnillo >
                    0.001f;


                for (
                    int i = 0;
                    i < segmentosOnda;
                    i++
                )
                {
                    GameObject segmento =
                        anillosOnda[anillo][i];


                    if (segmento == null)
                        continue;


                    if (!visible)
                    {
                        segmento.SetActive(false);
                        continue;
                    }


                    float anguloCircular =
                        (
                            (float)i /
                            segmentosOnda
                        ) *
                        Mathf.PI *
                        2f;


                    float x =
                        Mathf.Cos(
                            anguloCircular
                        ) *
                        radioActual;


                    float z =
                        Mathf.Sin(
                            anguloCircular
                        ) *
                        radioActual;


                    Vector3 posicion =
                        puntoChoque
                        + ejeY *
                        (
                            altura +
                            0.02f
                        )
                        + ejeX * x
                        + ejeZ * z;


                    segmento.SetActive(true);


                    segmento.transform.position =
                        posicion;


                    float anguloSiguiente =
                        (
                            (
                                (float)(i + 1) /
                                segmentosOnda
                            ) *
                            Mathf.PI *
                            2f
                        );


                    Vector3 siguientePosicion =
                        puntoChoque
                        + ejeY *
                        (
                            altura +
                            0.02f
                        )
                        + ejeX *
                        (
                            Mathf.Cos(
                                anguloSiguiente
                            ) *
                            radioActual
                        )
                        + ejeZ *
                        (
                            Mathf.Sin(
                                anguloSiguiente
                            ) *
                            radioActual
                        );


                    Vector3 direccion =
                        siguientePosicion -
                        posicion;


                    float longitud =
                        direccion.magnitude;


                    if (longitud > 0.001f)
                    {
                        segmento.transform.rotation =
                            Quaternion.FromToRotation(
                                Vector3.up,
                                direccion.normalized
                            );
                    }


                    float brillo =
                        Mathf.Sin(
                            progresoAnillo *
                            Mathf.PI
                        );


                    float grosor =
                        Mathf.Lerp(
                            anchoOnda * 0.35f,
                            anchoOnda *
                            multiplicadorGrosorOnda,
                            brillo
                        );


                    segmento.transform.localScale =
                        new Vector3(
                            grosor,
                            longitud * 0.5f,
                            grosor
                        );
                }
            }


            yield return null;
        }


        // ========================================================
        // DESAPARICIÓN
        // ========================================================

        float desaparicion = 0f;


        while (
            desaparicion <
            desaparicionOnda
        )
        {
            desaparicion +=
                Time.deltaTime;


            float p =
                Mathf.Clamp01(
                    desaparicion /
                    desaparicionOnda
                );


            float escala =
                1f -
                Mathf.SmoothStep(
                    0f,
                    1f,
                    p
                );


            for (
                int anillo = 0;
                anillo < cantidadAnillosOnda;
                anillo++
            )
            {
                if (
                    anillosOnda[anillo] ==
                    null
                )
                {
                    continue;
                }


                for (
                    int i = 0;
                    i < segmentosOnda;
                    i++
                )
                {
                    GameObject segmento =
                        anillosOnda[anillo][i];


                    if (segmento == null)
                        continue;


                    Vector3 escalaOriginal =
                        segmento
                            .transform
                            .localScale;


                    segmento
                        .transform
                        .localScale =
                        new Vector3(
                            escalaOriginal.x *
                            escala,

                            escalaOriginal.y,

                            escalaOriginal.z *
                            escala
                        );
                }
            }


            yield return null;
        }


        // ========================================================
        // APAGAR ONDA
        // ========================================================

        for (
            int anillo = 0;
            anillo < cantidadAnillosOnda;
            anillo++
        )
        {
            if (
                anillosOnda[anillo] ==
                null
            )
            {
                continue;
            }


            for (
                int i = 0;
                i < segmentosOnda;
                i++
            )
            {
                if (
                    anillosOnda[anillo][i] !=
                    null
                )
                {
                    anillosOnda[anillo][i]
                        .SetActive(false);
                }
            }
        }


        onda.SetActive(false);


        // ========================================================
        // CARGAR ESCENA
        // ========================================================

        if (
            tiempoAntesDeCambiar >
            0f
        )
        {
            yield return new WaitForSeconds(
                tiempoAntesDeCambiar
            );
        }


        if (
            string.IsNullOrEmpty(
                escenaSiguiente
            )
        )
        {
            Debug.LogWarning(
                "No se ha asignado una escena siguiente."
            );

            yield break;
        }


        Debug.Log(
            "🚀 Cargando escena: " +
            escenaSiguiente
        );


        SceneManager.LoadScene(
            escenaSiguiente
        );
    }


    // ============================================================
    // ⭐ CREAR ESTRELLAS
    // ============================================================

    private void CrearEstrellas()
    {
        estrellas =
            new GameObject[
                cantidadEstrellas
            ];

        posicionesEstrellas =
            new Vector3[
                cantidadEstrellas
            ];

        direccionesEstrellas =
            new Vector3[
                cantidadEstrellas
            ];

        velocidadesEstrellasArray =
            new float[
                cantidadEstrellas
            ];

        fasesEstrellas =
            new float[
                cantidadEstrellas
            ];

        amplitudesEstrellas =
            new float[
                cantidadEstrellas
            ];


        Material material =
            CrearMaterialEfecto(
                Color.white,
                2f
            );


        Vector3 ejeY =
            domo != null
            ? domo.up.normalized
            : Vector3.up;

        Vector3 ejeX =
            domo != null
            ? domo.right.normalized
            : Vector3.right;

        Vector3 ejeZ =
            domo != null
            ? domo.forward.normalized
            : Vector3.forward;


        for (
            int i = 0;
            i < cantidadEstrellas;
            i++
        )
        {
            GameObject estrella =
                GameObject.CreatePrimitive(
                    PrimitiveType.Sphere
                );


            estrella.name =
                "EstrellaDomo_" +
                i;


            PrepararObjetoEfecto(
                estrella
            );


            Renderer renderer =
                estrella.GetComponent<Renderer>();


            if (material != null)
            {
                renderer.sharedMaterial =
                    material;
            }


            Collider collider =
                estrella.GetComponent<Collider>();


            if (collider != null)
                collider.enabled = false;


            float theta =
                Random.Range(
                    0f,
                    Mathf.PI * 2f
                );


            float phi =
                Random.Range(
                    0.08f,
                    Mathf.PI * 0.48f
                );


            float radioLocal =
                Random.Range(
                    radioEstrellas * 0.72f,
                    radioEstrellas
                );


            float horizontal =
                Mathf.Sin(phi) *
                radioLocal;


            float altura =
                Mathf.Cos(phi) *
                radioLocal;


            float x =
                Mathf.Cos(theta) *
                horizontal;


            float z =
                Mathf.Sin(theta) *
                horizontal;


            Vector3 posicion =
                centro
                + ejeY * altura
                + ejeX * x
                + ejeZ * z;


            estrella.transform.position =
                posicion;


            float tamaño =
                Random.Range(
                    tamañoEstrellaMin,
                    tamañoEstrellaMax
                );


            estrella.transform.localScale =
                Vector3.one *
                tamaño;


            Vector3 direccion =
                Random.onUnitSphere;


            direccion =
                Vector3.ProjectOnPlane(
                    direccion,
                    ejeY
                ).normalized;


            if (
                direccion.sqrMagnitude <
                0.01f
            )
            {
                direccion =
                    ejeX;
            }


            direccionesEstrellas[i] =
                direccion;


            velocidadesEstrellasArray[i] =
                velocidadEstrellas *
                Random.Range(
                    1f - variacionEstrellas,
                    1f + variacionEstrellas
                );


            fasesEstrellas[i] =
                Random.Range(
                    0f,
                    Mathf.PI * 2f
                );


            amplitudesEstrellas[i] =
                Random.Range(
                    0.5f,
                    1.5f
                );


            posicionesEstrellas[i] =
                posicion;


            estrellas[i] =
                estrella;
        }
    }


    // ============================================================
    // ⭐ ANIMAR ESTRELLAS
    // ============================================================

    private void AnimarEstrellas()
    {
        if (estrellas == null)
            return;


        Vector3 ejeY =
            domo != null
            ? domo.up.normalized
            : Vector3.up;

        Vector3 ejeX =
            domo != null
            ? domo.right.normalized
            : Vector3.right;

        Vector3 ejeZ =
            domo != null
            ? domo.forward.normalized
            : Vector3.forward;


        for (
            int i = 0;
            i < estrellas.Length;
            i++
        )
        {
            if (estrellas[i] == null)
                continue;


            fasesEstrellas[i] +=
                velocidadesEstrellasArray[i] *
                Time.deltaTime;


            float fase =
                fasesEstrellas[i];


            float movimientoX =
                Mathf.Sin(
                    fase * 0.73f
                ) *
                movimientoEstrellas *
                amplitudesEstrellas[i];


            float movimientoZ =
                Mathf.Cos(
                    fase * 0.61f
                ) *
                movimientoEstrellas *
                amplitudesEstrellas[i];


            float movimientoY =
                Mathf.Sin(
                    fase * 0.47f
                ) *
                movimientoEstrellas *
                0.35f;


            Vector3 offset =
                ejeX * movimientoX
                + ejeZ * movimientoZ
                + ejeY * movimientoY;


            estrellas[i]
                .transform
                .position =
                posicionesEstrellas[i]
                + offset;


            float brillo =
                0.75f +
                Mathf.Sin(
                    fase * 1.7f
                ) *
                0.18f;


            float escalaBase =
                Mathf.Lerp(
                    tamañoEstrellaMin,
                    tamañoEstrellaMax,
                    0.5f
                );


            estrellas[i]
                .transform
                .localScale =
                Vector3.one *
                escalaBase *
                brillo;
        }
    }
}