using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class SelectorAsteroidesDomo : MonoBehaviour
{
    [System.Serializable]
    public class OpcionAsteroide
    {
        [Header("ASTEROIDE")]
        public Transform asteroide;

        [Header("RENDER")]
        public Renderer rendererAsteroide;

        [Header("ESCENA")]
        public string nombreEscena;

        [Header("EXPLOSION")]
        [Tooltip("Prefab de partículas específico para este asteroide.")]
        public ParticleSystem particulasExplosion;

        [Tooltip("Color que tendrán las partículas de este asteroide.")]
        public Color colorParticulas = Color.white;

        [Tooltip("Escala de la explosión de este asteroide.")]
        public float escalaExplosion = 1f;
    }

    [Header("ASTEROIDES / NIVELES")]
    public OpcionAsteroide[] opciones;

    [Header("TIEMPO")]
    public float tiempoPorAsteroide = 2f;

    [Header("DOMO - COMPENSACIÓN NDI")]
    public bool modoDomoNDI = true;
    [Min(0f)] public float latenciaNDI = 0.25f;

    [Header("CRECIMIENTO")]
    [Range(1f, 1.20f)]
    public float multiplicadorEscala = 1.06f;

    [Range(0.1f, 3f)]
    public float velocidadCrecimiento = 1.2f;

    [Header("BRILLO")]
    [Range(1f, 5f)]
    public float intensidadBrillo = 2.5f;

    [Header("AUDIO")]
    public AudioClip sonidoSelector;
    public AudioClip sonidoExplosion;

    [Range(0f, 1f)]
    public float volumenSelector = 0.8f;

    [Range(0f, 1f)]
    public float volumenExplosion = 1f;

    public AudioSource audioSource;

    [Header("EXPLOSION GENERAL")]
    public bool cambiarColorParticulas = true;
    public Color colorParticulaPorDefecto = Color.white;

    [Header("EXPLOSION")]
    public float duracionExplosion = 0.25f;

    [Header("FADE")]
    public float duracionFadeIn = 1f;
    public float duracionFadeOut = 1f;

    [Header("CONTROLES")]
    [Tooltip("Permite seleccionar el nivel con la tecla SPACE.")]
    [SerializeField] private bool usarTeclado = true;
    [Tooltip("Permite seleccionar el nivel con el botón arcade SELECT.")]
    [SerializeField] private bool usarBotonArcade = true;

    private int indiceActual = 0;
    private float tiempoActual = 0f;
    private bool seleccionActiva = true;
    private bool cargandoEscena = false;

    // Historial de las opciones que Unity ha mostrado. Permite seleccionar
    // la opción que el jugador está viendo en la señal NDI retrasada.
    private struct CambioSeleccion
    {
        public int indice;
        public double tiempo;
    }

    private readonly List<CambioSeleccion> historialSeleccion =
        new List<CambioSeleccion>();

    private Vector3[] escalasOriginales;

    // Referencia al administrador serial persistente.
    private ArcadeSerialInput arcadeInput;
    private bool selectEventSubscribed = false;

    // AHORA SE GUARDAN TODOS LOS MATERIALES
    private Material[][] materiales;
    private Color[][] emisionesOriginales;

    private Canvas canvasFade;
    private UnityEngine.UI.Image imagenFade;

    // =========================================================
    // START
    // =========================================================

    void Start()
    {
        CrearSistemaFade();

        if (opciones == null || opciones.Length == 0)
        {
            Debug.LogError(
                "❌ SelectorAsteroidesDomo: No hay asteroides configurados."
            );

            enabled = false;
            return;
        }

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;

        escalasOriginales = new Vector3[opciones.Length];

        materiales = new Material[opciones.Length][];
        emisionesOriginales = new Color[opciones.Length][];

        // =====================================================
        // GUARDAR INFORMACION ORIGINAL
        // =====================================================

        for (int i = 0; i < opciones.Length; i++)
        {
            if (opciones[i].asteroide != null)
            {
                escalasOriginales[i] =
                    opciones[i].asteroide.localScale;
            }
            else
            {
                Debug.LogWarning(
                    "⚠️ Falta asignar Asteroide en Element " + i
                );
            }

            // GUARDAR TODOS LOS MATERIALES

            if (opciones[i].rendererAsteroide != null)
            {
                materiales[i] =
                    opciones[i].rendererAsteroide.materials;

                emisionesOriginales[i] =
                    new Color[materiales[i].Length];

                for (int j = 0; j < materiales[i].Length; j++)
                {
                    Material mat = materiales[i][j];

                    if (
                        mat != null &&
                        mat.HasProperty("_EmissionColor")
                    )
                    {
                        emisionesOriginales[i][j] =
                            mat.GetColor("_EmissionColor");
                    }
                    else
                    {
                        emisionesOriginales[i][j] = Color.black;
                    }
                }
            }
            else
            {
                Debug.LogWarning(
                    "⚠️ Falta asignar Renderer en Element " + i
                );
            }

            // COMPROBAR PARTICULA

            if (opciones[i].particulasExplosion == null)
            {
                Debug.LogWarning(
                    "⚠️ Falta asignar partículas de explosión en Element " +
                    i + "."
                );
            }
        }

        // =====================================================
        // REINICIAR
        // =====================================================

        ReiniciarTodos();

        indiceActual = 0;

        // ACTIVAR PRIMER ASTEROIDE

        ActivarAsteroide(indiceActual);

        StartCoroutine(FadeIn());

        // Conectar SELECT después de que los objetos hayan inicializado
        // sus componentes Awake. ArcadeSerialInput.Instance se establece
        // en Awake, antes de que Unity ejecute Start.
        SuscribirBotonSelect();
    }

    // =========================================================
    // UPDATE
    // =========================================================

    void Update()
    {
        if (!seleccionActiva)
            return;

        tiempoActual += Time.deltaTime;

        ActualizarEfectoActual();

        if (usarTeclado && Input.GetKeyDown(KeyCode.Space))
        {
            SeleccionarNivel();
            return;
        }

        if (tiempoActual >= tiempoPorAsteroide)
        {
            SiguienteAsteroide();
        }
    }

    // =========================================================
    // CONTROLES ARCADE - BOTON SELECT
    // =========================================================

    private void SuscribirBotonSelect()
    {
        if (!usarBotonArcade || selectEventSubscribed)
            return;

        arcadeInput = ArcadeSerialInput.Instance;

        if (arcadeInput == null)
        {
            Debug.LogWarning(
                "SelectorAsteroidesDomo: No se encontró ArcadeSerialInput. " +
                "Comprueba que ArcadeInputManager esté en la escena inicial."
            );
            return;
        }

        arcadeInput.onSelectChanged.AddListener(OnSelectChanged);
        selectEventSubscribed = true;

        Debug.Log("SelectorAsteroidesDomo: botón SELECT conectado.");
    }

    private void DesuscribirBotonSelect()
    {
        if (!selectEventSubscribed || arcadeInput == null)
            return;

        arcadeInput.onSelectChanged.RemoveListener(OnSelectChanged);
        selectEventSubscribed = false;
    }

    private void OnDisable()
    {
        DesuscribirBotonSelect();
    }

    private void OnSelectChanged(bool pressed)
    {
        // Ejecutar la selección solamente al presionar, no al soltar.
        if (!pressed || !usarBotonArcade)
            return;

        if (!seleccionActiva || cargandoEscena)
            return;

        SeleccionarNivel();
    }

    // =========================================================
    // EFECTO DEL ASTEROIDE
    // =========================================================

    void ActualizarEfectoActual()
    {
        if (indiceActual < 0 || indiceActual >= opciones.Length)
            return;

        Transform asteroide =
            opciones[indiceActual].asteroide;

        if (asteroide == null)
            return;

        // PULSO

        float pulso = (1f - Mathf.Cos(
            tiempoActual * velocidadCrecimiento * Mathf.PI
        )) * 0.5f;

        pulso = Mathf.SmoothStep(0f, 1f, pulso);

        // ESCALA

        float escala =
            1f +
            (multiplicadorEscala - 1f) * pulso;

        asteroide.localScale =
            escalasOriginales[indiceActual] * escala;

        // BRILLO EN TODOS LOS MATERIALES

        if (
            materiales[indiceActual] == null ||
            emisionesOriginales[indiceActual] == null
        )
            return;

        for (
            int j = 0;
            j < materiales[indiceActual].Length;
            j++
        )
        {
            Material material = materiales[indiceActual][j];

            if (material == null)
                continue;

            Debug.Log(
                "ASTEROIDE: " + opciones[indiceActual].asteroide.name +
                " | MATERIAL: " + material.name +
                " | SHADER: " + material.shader.name +
                " | EMISSION: " + material.HasProperty("_EmissionColor")
            );

            Color emisionOriginal =
                emisionesOriginales[indiceActual][j];

            Color baseColor;

            if (emisionOriginal.maxColorComponent > 0.001f)
            {
                baseColor = emisionOriginal;
            }
            else if (material.HasProperty("_BaseColor"))
            {
                baseColor = material.GetColor("_BaseColor");
            }
            else if (material.HasProperty("_Color"))
            {
                baseColor = material.GetColor("_Color");
            }
            else
            {
                baseColor = Color.white;
            }

            Color brillo =
                baseColor *
                Mathf.Lerp(1f, intensidadBrillo, pulso);

            material.EnableKeyword("_EMISSION");

            material.SetColor(
                "_EmissionColor",
                brillo
            );
        }
    }

    // =========================================================
    // ACTIVAR ASTEROIDE
    // =========================================================

    void ActivarAsteroide(int indice)
    {
        tiempoActual = 0f;

        historialSeleccion.Add(new CambioSeleccion
        {
            indice = indice,
            tiempo = Time.realtimeSinceStartupAsDouble
        });

        ReproducirSonidoSelector();

        Debug.Log(
            "⭐ ASTEROIDE ACTIVO: " +
            (indice + 1) +
            " | ESCENA: " +
            opciones[indice].nombreEscena
        );

        Debug.Log(
            "🎨 COLOR PARTICULA: " +
            opciones[indice].colorParticulas
        );
    }

    // =========================================================
    // SIGUIENTE ASTEROIDE
    // =========================================================

    void SiguienteAsteroide()
    {
        RestaurarAsteroide(indiceActual);

        indiceActual++;

        if (indiceActual >= opciones.Length)
        {
            indiceActual = 0;

            Debug.Log("🔄 LOOP → ASTEROIDE 1");
        }

        ActivarAsteroide(indiceActual);
    }

    // =========================================================
    // SELECCIONAR NIVEL
    // =========================================================

    int ObtenerIndiceVisible()
    {
        
        if (!modoDomoNDI)
            return indiceActual;

        double tiempoVisible = Time.realtimeSinceStartupAsDouble -
            Mathf.Max(0f, latenciaNDI);

        // Buscar la última opción activada antes del instante que
        // actualmente está viendo el jugador en el domo.
        for (int i = historialSeleccion.Count - 1; i >= 0; i--)
        {
            if (historialSeleccion[i].tiempo <= tiempoVisible)
                return historialSeleccion[i].indice;
        }

        // El primer asteroide aún no ha llegado a la pantalla receptora.
        return -1;
    }

    void SeleccionarNivel()
{
    if (AudioUnaVez.BloqueandoEntrada)
        return;

    if (cargandoEscena)
        return;

        int indiceSeleccionado = ObtenerIndiceVisible();

        if (indiceSeleccionado < 0 || indiceSeleccionado >= opciones.Length)
            return;

        string escena = opciones[indiceSeleccionado].nombreEscena;

        if (string.IsNullOrEmpty(escena))
        {
            Debug.LogError(
                "❌ El asteroide no tiene nombre de escena."
            );

            return;
        }

        cargandoEscena = true;
        seleccionActiva = false;

        // Si Unity ya pasó al siguiente nivel, volver al que realmente
        // vio el jugador. La explosión también debe pertenecer a ese nivel.
        if (indiceSeleccionado != indiceActual)
        {
            RestaurarAsteroide(indiceActual);
            indiceActual = indiceSeleccionado;
        }

        StartCoroutine(
            ExplosionarYEntrar(escena)
        );
    }

    // =========================================================
    // OBTENER CENTRO REAL DEL ASTEROIDE
    // =========================================================

    Vector3 ObtenerCentroRealAsteroide(int indice)
    {
        if (indice < 0 || indice >= opciones.Length)
            return transform.position;

        Transform asteroide = opciones[indice].asteroide;

        if (asteroide == null)
            return transform.position;

        Renderer[] renderers =
            asteroide.GetComponentsInChildren<Renderer>(true);

        if (renderers == null || renderers.Length == 0)
            return asteroide.position;

        Bounds bounds = renderers[0].bounds;

        for (int i = 1; i < renderers.Length; i++)
        {
            bounds.Encapsulate(renderers[i].bounds);
        }

        return bounds.center;
    }

    // =========================================================
    // EXPLOSION + FADE OUT + ESCENA
    // =========================================================

    IEnumerator ExplosionarYEntrar(string escena)
    {
        Transform asteroide =
            opciones[indiceActual].asteroide;

        if (asteroide == null)
        {
            Debug.LogError("❌ El asteroide no existe.");

            yield return StartCoroutine(FadeOut());

            SceneManager.LoadScene(escena);

            yield break;
        }

        // CENTRO REAL DEL ASTEROIDE

        Vector3 posicionExplosion =
            ObtenerCentroRealAsteroide(indiceActual);

        Debug.Log(
            "🎯 CENTRO REAL DE EXPLOSION: " +
            posicionExplosion
        );

        // CRECIMIENTO FINAL

        Vector3 escalaInicial = asteroide.localScale;

        float tiempo = 0f;

        while (tiempo < duracionExplosion)
        {
            tiempo += Time.deltaTime;

            float t = Mathf.Clamp01(
                tiempo / duracionExplosion
            );

            float escala = Mathf.Lerp(1f, 1.35f, t);

            asteroide.localScale = escalaInicial * escala;

            yield return null;
        }

        // VOLVER A CALCULAR EL CENTRO

        posicionExplosion =
            ObtenerCentroRealAsteroide(indiceActual);

        Debug.Log(
            "🎯 POSICION FINAL EXPLOSION: " +
            posicionExplosion
        );

        // PARTICULA DEL ASTEROIDE ACTUAL

        ParticleSystem prefabParticula =
            opciones[indiceActual].particulasExplosion;

        ParticleSystem explosion = null;

        if (prefabParticula != null)
        {
            Debug.Log(
                "🔥 CREANDO PARTICULA DEL ASTEROIDE " +
                (indiceActual + 1)
            );

            // INSTANCIAR

            explosion = Instantiate(
                prefabParticula,
                posicionExplosion,
                Quaternion.identity
            );

            explosion.transform.position = posicionExplosion;
            explosion.transform.rotation = Quaternion.identity;

            explosion.transform.localScale =
                Vector3.one *
                opciones[indiceActual].escalaExplosion;

            explosion.gameObject.SetActive(true);

            // OBTENER COLOR

            Color colorExplosion =
                opciones[indiceActual].colorParticulas;

            if (colorExplosion == Color.clear)
            {
                colorExplosion = colorParticulaPorDefecto;
            }

            // BUSCAR TODOS LOS PARTICLE SYSTEMS

            ParticleSystem[] sistemas =
                explosion.GetComponentsInChildren<ParticleSystem>(true);

            if (sistemas.Length == 0)
            {
                Debug.LogWarning(
                    "⚠️ El prefab no contiene Particle Systems."
                );
            }

            // CONFIGURAR CADA SISTEMA

            foreach (ParticleSystem sistema in sistemas)
            {
                sistema.Stop(
                    true,
                    ParticleSystemStopBehavior.StopEmittingAndClear
                );

                if (cambiarColorParticulas)
                {
                    ParticleSystem.MainModule main = sistema.main;

                    main.startColor = colorExplosion;
                }

                sistema.Play(true);
            }

            Debug.Log(
                "🎨 COLOR DE EXPLOSION: " +
                colorExplosion
            );

            // SONIDO

            if (audioSource != null && sonidoExplosion != null)
            {
                audioSource.PlayOneShot(
                    sonidoExplosion,
                    volumenExplosion
                );
            }

            // OCULTAR ASTEROIDE

            Renderer[] renderersAsteroide =
                asteroide.GetComponentsInChildren<Renderer>(true);

            foreach (Renderer renderer in renderersAsteroide)
            {
                renderer.enabled = false;
            }

            // ESPERAR A TODAS LAS PARTICULAS

            yield return new WaitUntil(() =>
            {
                if (explosion == null)
                    return true;

                ParticleSystem[] sistemasActuales =
                    explosion.GetComponentsInChildren<ParticleSystem>(true);

                foreach (ParticleSystem sistema in sistemasActuales)
                {
                    if (sistema.IsAlive(true))
                        return false;
                }

                return true;
            });

            Debug.Log("✨ EXPLOSION TERMINADA");

            // DESTRUIR

            if (explosion != null)
            {
                Destroy(explosion.gameObject);
            }
        }
        else
        {
            Debug.LogError(
                "❌ NO HAY PARTICULAS ASIGNADAS PARA EL ASTEROIDE " +
                (indiceActual + 1)
            );

            if (audioSource != null && sonidoExplosion != null)
            {
                audioSource.PlayOneShot(
                    sonidoExplosion,
                    volumenExplosion
                );
            }

            yield return new WaitForSeconds(0.5f);

            Renderer[] renderersAsteroide =
                asteroide.GetComponentsInChildren<Renderer>(true);

            foreach (Renderer renderer in renderersAsteroide)
            {
                renderer.enabled = false;
            }
        }

        // FADE OUT

        Debug.Log("⬛ INICIANDO FADE OUT");

        yield return StartCoroutine(FadeOut());

        // CARGAR NIVEL

        Debug.Log("🎮 CARGANDO NIVEL: " + escena);

        SceneManager.LoadScene(escena);
    }

    // =========================================================
    // CREAR SISTEMA DE FADE
    // =========================================================

    void CrearSistemaFade()
    {
        GameObject canvasObject = new GameObject("FadeCanvas");

        canvasFade = canvasObject.AddComponent<Canvas>();

        canvasFade.renderMode = RenderMode.ScreenSpaceOverlay;

        canvasFade.sortingOrder = 9999;

        canvasFade.gameObject.AddComponent<UnityEngine.UI.CanvasScaler>();

        canvasFade.gameObject.AddComponent<UnityEngine.UI.GraphicRaycaster>();

        GameObject imagenObject = new GameObject("Fade");

        imagenObject.transform.SetParent(
            canvasFade.transform,
            false
        );

        imagenFade = imagenObject.AddComponent<UnityEngine.UI.Image>();

        imagenFade.color = Color.black;

        RectTransform rect = imagenFade.rectTransform;

        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;

        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Color color = imagenFade.color;

        color.a = 1f;

        imagenFade.color = color;
    }

    // =========================================================
    // FADE IN
    // =========================================================

    IEnumerator FadeIn()
    {
        if (imagenFade == null)
            yield break;

        float tiempo = 0f;

        Color color = Color.black;

        color.a = 1f;

        imagenFade.color = color;

        while (tiempo < duracionFadeIn)
        {
            tiempo += Time.deltaTime;

            float alpha = Mathf.Clamp01(
                tiempo / Mathf.Max(0.01f, duracionFadeIn)
            );

            color.a = 1f - alpha;

            imagenFade.color = color;

            yield return null;
        }

        color.a = 0f;

        imagenFade.color = color;
    }

    // =========================================================
    // FADE OUT
    // =========================================================

    IEnumerator FadeOut()
    {
        if (imagenFade == null)
            yield break;

        float tiempo = 0f;

        Color color = Color.black;

        color.a = 0f;

        imagenFade.color = color;

        while (tiempo < duracionFadeOut)
        {
            tiempo += Time.deltaTime;

            float alpha = Mathf.Clamp01(
                tiempo / duracionFadeOut
            );

            color.a = alpha;

            imagenFade.color = color;

            yield return null;
        }

        color.a = 1f;

        imagenFade.color = color;
    }

    // =========================================================
    // SONIDO SELECTOR
    // =========================================================

    void ReproducirSonidoSelector()
    {
        if (audioSource == null || sonidoSelector == null)
            return;

        audioSource.PlayOneShot(
            sonidoSelector,
            volumenSelector
        );
    }

    // =========================================================
    // RESTAURAR ASTEROIDE
    // =========================================================

    void RestaurarAsteroide(int indice)
    {
        if (indice < 0 || indice >= opciones.Length)
            return;

        if (opciones[indice].asteroide != null)
        {
            opciones[indice].asteroide.localScale =
                escalasOriginales[indice];

            opciones[indice].asteroide.gameObject.SetActive(true);

            Renderer[] renderers =
                opciones[indice].asteroide
                .GetComponentsInChildren<Renderer>(true);

            foreach (Renderer renderer in renderers)
            {
                renderer.enabled = true;
            }
        }

        // RESTAURAR TODOS LOS MATERIALES

        if (
            materiales[indice] != null &&
            emisionesOriginales[indice] != null
        )
        {
            for (int j = 0; j < materiales[indice].Length; j++)
            {
                Material material = materiales[indice][j];

                if (
                    material != null &&
                    material.HasProperty("_EmissionColor")
                )
                {
                    material.SetColor(
                        "_EmissionColor",
                        emisionesOriginales[indice][j]
                    );
                }
            }
        }
    }

    // =========================================================
    // REINICIAR TODOS
    // =========================================================

    void ReiniciarTodos()
    {
        if (opciones == null)
            return;

        for (int i = 0; i < opciones.Length; i++)
        {
            RestaurarAsteroide(i);
        }
    }
}
