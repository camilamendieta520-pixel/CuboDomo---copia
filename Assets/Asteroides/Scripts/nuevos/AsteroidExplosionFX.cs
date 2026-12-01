using UnityEngine;
using System.Collections;

public partial class AsteroidBeatManager
{
    // ============================================================
    // 💥 EXPLOSIÓN NORMAL
    // ============================================================

    IEnumerator ExplotarAsteroide(
        EstadoAsteroide estado,
        int jugador)
    {
        if (
            estado == null || 
            estado.objeto == null
        )
        {
            yield break;
        }

        GameObject asteroide =
            estado.objeto;

        Vector3 posicion =
            Vector3Segura(
                asteroide.transform.position,
                estado.posicionOriginal
            );

        Quaternion rotacion =
            RotacionSegura(
                asteroide.transform.rotation
            );

        Vector3 escala =
            EscalaSegura(
                estado.escalaOriginal
            );

        Color color =
            ObtenerColor(
                estado.color
            );

        // Ocultar el asteroide primero para que no se solape
        // visualmente con el inicio de la explosión.
        SetRenderers(
            asteroide,
            false
        );

        // Crear y reproducir las partículas inmediatamente.
        InstanciarExplosionParticulas(
            posicion,
            rotacion,
            color,
            estado.color
        );

        float tiempo = 0f;

        // La fase invisible del asteroide no debe bloquear la regeneración
        // durante los 0.35 s completos. Las partículas siguen teniendo su vida propia.
        float duracionExplosionVisual = Mathf.Min(duracionExplosion, 0.12f);

        while (
            tiempo < duracionExplosionVisual &&
            asteroide != null
        )
        {
            tiempo += Time.deltaTime;

            float t =
                Mathf.Clamp01(
                    tiempo /
                    Mathf.Max(
                        duracionExplosion,
                        0.001f
                    )
                );

            float golpe =
                Mathf.Sin(
                    t * Mathf.PI
                );

            Vector3 nuevaEscala =
                escala *
                Mathf.Lerp(
                    1f,
                    aumentoExplosion,
                    golpe
                );

            if (Vector3Valido(nuevaEscala))
            {
                asteroide.transform.localScale =
                    nuevaEscala;
            }

            yield return null;
        }

        estado.explotando = false;

        if (bloquearRegeneracion || finalIniciado || juegoTerminado)
        {
            estado.regenerando = false;

            if (asteroide != null)
            {
                SetRenderers(asteroide, false);
                asteroide.transform.localScale = escala;
            }

            yield break;
        }

        estado.regenerando = true;

// Mantener el asteroide invisible durante 5 segundos.
SetRenderers(asteroide, false);
asteroide.transform.localScale = Vector3.zero;

yield return new WaitForSeconds(2f); //aquiiiiii el tiempo

        if (bloquearRegeneracion || finalIniciado || juegoTerminado)
        {
            estado.regenerando = false;

            if (asteroide != null)
            {
                SetRenderers(asteroide, false);
                asteroide.transform.localScale = escala;
            }

            yield break;
        }

        if (asteroide == null)
            yield break;

        asteroide.transform.position =
            estado.posicionOriginal;

        asteroide.transform.rotation =
            estado.rotacionOriginal;

        asteroide.transform.localScale = escala * 0.05f;

        SetRenderers(
            asteroide,
            true
        );

        // Regeneración rápida definida en este archivo para no tocar
        // AsteroidBeatManager ni duplicar su método original.
        yield return StartCoroutine(
            RegenerarAsteroideRapido(
                estado,
                escala
            )
        );

        RestaurarMaterial(
            estado
        );

        estado.activoBeat = false;
        estado.explotando = false;
        estado.regenerando = false;
    }




    // ============================================================
    // ⚡ REGENERACIÓN RÁPIDA
    // ============================================================

    IEnumerator RegenerarAsteroideRapido(
        EstadoAsteroide estado,
        Vector3 escala)
    {
        if (estado == null || estado.objeto == null)
            yield break;

        if (bloquearRegeneracion || finalIniciado || juegoTerminado)
        {
            estado.regenerando = false;
            SetRenderers(estado.objeto, false);
            yield break;
        }

        GameObject asteroide = estado.objeto;
        escala = EscalaSegura(escala);

        // 0.08 s: vuelve rápido, pero dura suficientes fotogramas para percibirse.
        const float duracionRapida = 1f;
        float tiempo = 0f;

        asteroide.transform.localScale = escala * 0.05f;
        SetRenderers(asteroide, true);

        while (
            tiempo < duracionRapida &&
            asteroide != null &&
            !bloquearRegeneracion &&
            !finalIniciado &&
            !juegoTerminado)
        {
            tiempo += Time.deltaTime;

            float t = Mathf.Clamp01(tiempo / duracionRapida);
            float suave = Mathf.SmoothStep(0f, 1f, t);
            float factor = Mathf.Lerp(0.05f, 1f, suave);

            asteroide.transform.localScale = escala * factor;
            yield return null;
        }

        if (asteroide != null)
        {
            asteroide.transform.localScale = escala;
            RestaurarMaterial(estado);
        }

        estado.activoBeat = false;
        estado.explotando = false;
        estado.regenerando = false;
    }


    // ============================================================
    // ✨ PARTICULAS
    // ============================================================

    void InstanciarExplosionParticulas(
        Vector3 posicion,
        Quaternion rotacion,
        Color color,
        string colorAsteroide)
    {
        GameObject prefabElegido = null;

        switch (colorAsteroide)
        {
            case "rojo":
                prefabElegido = prefabParticulasRojo;
                break;

            case "azul":
                prefabElegido = prefabParticulasAzul;
                break;

            case "amarillo":
                prefabElegido = prefabParticulasAmarillo;
                break;

            case "morado":
                prefabElegido = prefabParticulasMorado;
                break;
        }

        if (prefabElegido == null)
        {
            Debug.LogWarning(
                "No hay partículas asignadas para: " + colorAsteroide);
            return;
        }

        // Instanciar el efecto inmediatamente, en la posición del impacto.
        GameObject efecto = Instantiate(
            prefabElegido,
            posicion,
            rotacion);

        // Asegurar que el objeto y sus sistemas estén activos.
        efecto.SetActive(true);

        // Reproducir los sistemas sin detenerlos y limpiarlos primero.
        // Así evitamos el coste adicional de Stop(StopEmittingAndClear).
        ParticleSystem[] sistemas =
            efecto.GetComponentsInChildren<ParticleSystem>(true);

        foreach (ParticleSystem sistema in sistemas)
        {
            if (sistema == null)
                continue;

            sistema.gameObject.SetActive(true);

            var main = sistema.main;
            main.startDelay = 0f;
            main.playOnAwake = false;

            sistema.Play(true);
        }

        // Conservar la duración calculada en caché para destruir el efecto.
        float tiempo;

        if (!duracionParticulasCache.TryGetValue(prefabElegido, out tiempo))
        {
            PrepararDuracionParticula(prefabElegido);

            if (!duracionParticulasCache.TryGetValue(prefabElegido, out tiempo))
                tiempo = 5f;
        }

        Destroy(efecto, Mathf.Max(tiempo, 0.1f));
    }


    // ============================================================
    // 💥 MÉTODO ANTIGUO
    // ============================================================

    void CrearExplosionFinalWOW(
        Vector3 posicion,
        Color color)
    {
        GameObject fx =
            new GameObject(
                "EXPLOSION_FINAL_WOW"
            );

        fx.transform.position = posicion;


        // ========================================================
        // FLASH
        // ========================================================

        GameObject flash =
            GameObject.CreatePrimitive(
                PrimitiveType.Sphere
            );

        flash.name = "FLASH_FINAL";

        flash.transform.SetParent(fx.transform);

        flash.transform.localPosition =
            Vector3.zero;

        flash.transform.localScale =
            Vector3.one *
            tamañoExplosionFinal *
            0.18f;

        Renderer flashRenderer =
            flash.GetComponent<Renderer>();

        if (flashRenderer != null)
        {
            flashRenderer.sharedMaterial =
                materialBlanco;
        }

        DestroyCollider(flash);


        // ========================================================
        // NÚCLEO
        // ========================================================

        GameObject nucleo =
            GameObject.CreatePrimitive(
                PrimitiveType.Sphere
            );

        nucleo.name = "NUCLEO_FINAL";

        nucleo.transform.SetParent(fx.transform);

        nucleo.transform.localPosition =
            Vector3.zero;

        nucleo.transform.localScale =
            Vector3.one *
            tamañoExplosionFinal *
            0.10f;

        Renderer nucleoRenderer =
            nucleo.GetComponent<Renderer>();

        if (nucleoRenderer != null)
        {
            nucleoRenderer.sharedMaterial =
                ObtenerMaterialCache(color);
        }

        DestroyCollider(nucleo);


        // ========================================================
        // FRAGMENTOS GRANDES
        // ========================================================

        for (
            int i = 0;
            i < fragmentosFinales;
            i++)
        {
            CrearFragmentoAsteroideOptimizado(
                posicion,
                color,
                tamañoExplosionFinal,
                false
            );
        }


        // ========================================================
        // FRAGMENTOS PEQUEÑOS
        // ========================================================

        for (
            int i = 0;
            i < fragmentosPequenosFinales;
            i++)
        {
            CrearFragmentoAsteroideOptimizado(
                posicion,
                color,
                tamañoExplosionFinal,
                true
            );
        }


        // ========================================================
        // RAYOS
        // ========================================================

        if (usarRayos)
        {
            int rayos =
                Mathf.Min(
                    rayosFinales,
                    12
                );

            for (
                int i = 0;
                i < rayos;
                i++)
            {
                CrearRayoExplosionOptimizado(
                    posicion,
                    color,
                    tamañoExplosionFinal
                );
            }
        }


        // ========================================================
        // ONDAS
        // ========================================================

        if (usarOnda)
        {
            CrearAnilloExplosionOptimizado(
                posicion,
                color,
                tamañoExplosionFinal
            );

            CrearAnilloExplosionOptimizado(
                posicion,
                Color.white,
                tamañoExplosionFinal * 0.65f
            );
        }


        // ========================================================
        // FLASH
        // ========================================================

        StartCoroutine(
            AnimarFlashExplosionFinalOptimizado(
                fx,
                flash,
                nucleo,
                tamañoExplosionFinal,
                color
            )
        );
    }


    // ============================================================
    // ✨ ANIMAR FLASH FINAL
    // ============================================================

    IEnumerator AnimarFlashExplosionFinalOptimizado(
        GameObject fx,
        GameObject flash,
        GameObject nucleo,
        float tamaño,
        Color color)
    {
        float tiempo = 0f;

        Renderer nucleoRenderer = null;

        if (nucleo != null)
        {
            nucleoRenderer =
                nucleo.GetComponent<Renderer>();
        }

        while (
            tiempo < duracionExplosionFinal &&
            fx != null
        )
        {
            tiempo += Time.deltaTime;

            float t =
                Mathf.Clamp01(
                    tiempo /
                    Mathf.Max(
                        duracionExplosionFinal,
                        0.001f
                    )
                );

            float golpe =
                Mathf.Sin(
                    t * Mathf.PI
                );


            if (flash != null)
            {
                float escalaFlash =
                    Mathf.Lerp(
                        0.02f,
                        1.2f,
                        golpe
                    );

                flash.transform.localScale =
                    Vector3.one *
                    tamaño *
                    escalaFlash;
            }


            if (nucleo != null)
            {
                float escalaNucleo =
                    Mathf.Lerp(
                        0.02f,
                        0.75f,
                        golpe
                    );

                nucleo.transform.localScale =
                    Vector3.one *
                    tamaño *
                    escalaNucleo;

                if (
                    nucleoRenderer != null &&
                    nucleoRenderer.sharedMaterial != null
                )
                {
                    Material mat =
                        nucleoRenderer.sharedMaterial;

                    if (
                        mat.HasProperty(
                            "_EmissionColor"
                        )
                    )
                    {
                        mat.SetColor(
                            "_EmissionColor",
                            color *
                            Mathf.Lerp(
                                2f,
                                intensidadExplosionFinal,
                                golpe
                            )
                        );
                    }
                }
            }

            yield return null;
        }

        if (fx != null)
        {
            Destroy(fx);
        }
    }


    // ============================================================
    // 🪨 FRAGMENTO OPTIMIZADO
    // ============================================================

    void CrearFragmentoAsteroideOptimizado(
        Vector3 posicion,
        Color color,
        float tamaño,
        bool pequeño)
    {
        GameObject fragmento =
            GameObject.CreatePrimitive(
                PrimitiveType.Cube
            );

        fragmento.name =
            pequeño
            ? "FRAGMENTO_PEQUENO"
            : "FRAGMENTO_ASTEROIDE";

        fragmento.transform.position =
            posicion;

        float escalaBase =
            pequeño
            ? Random.Range(0.025f, 0.055f)
            : Random.Range(0.045f, 0.11f);

        fragmento.transform.localScale =
            new Vector3(
                escalaBase * Random.Range(0.6f, 1.5f),
                escalaBase * Random.Range(0.5f, 1.4f),
                escalaBase * Random.Range(0.6f, 1.6f)
            ) * tamaño;

        fragmento.transform.rotation =
            Random.rotation;

        Renderer r =
            fragmento.GetComponent<Renderer>();

        if (r != null)
        {
            Color colorRoca =
                Color.Lerp(
                    color,
                    Color.white,
                    Random.Range(
                        0.05f,
                        0.25f
                    )
                );

            r.sharedMaterial =
                ObtenerMaterialCache(
                    colorRoca
                );
        }

        DestroyCollider(
            fragmento
        );

        Vector3 direccion =
            Random.onUnitSphere;

        if (!Vector3Valido(direccion))
        {
            direccion = Vector3.up;
        }

        direccion.Normalize();

        float distancia;

        if (pequeño)
        {
            distancia =
                tamaño *
                Random.Range(
                    0.7f,
                    1.6f
                );
        }
        else
        {
            distancia =
                tamaño *
                Random.Range(
                    0.35f,
                    radioExplosion
                );
        }

        StartCoroutine(
            AnimarFragmento(
                fragmento,
                direccion,
                distancia
            )
        );
    }


    // ============================================================
    // 🪨 ANIMAR FRAGMENTO
    // ============================================================

    IEnumerator AnimarFragmento(
        GameObject fragmento,
        Vector3 direccion,
        float distancia)
    {
        float tiempo = 0f;

        float duracion =
            Random.Range(
                0.35f,
                0.80f
            );

        Vector3 inicio =
            fragmento.transform.position;

        Vector3 final =
            inicio +
            direccion *
            distancia;

        Vector3 escalaInicial =
            fragmento.transform.localScale;

        while (
            tiempo < duracion &&
            fragmento != null
        )
        {
            tiempo += Time.deltaTime;

            float t =
                Mathf.Clamp01(
                    tiempo /
                    duracion
                );

            float movimiento =
                Mathf.SmoothStep(
                    0f,
                    1f,
                    t
                );

            fragmento.transform.position =
                Vector3.Lerp(
                    inicio,
                    final,
                    movimiento
                );

            fragmento.transform.Rotate(
                500f * Time.deltaTime,
                700f * Time.deltaTime,
                300f * Time.deltaTime
            );

            fragmento.transform.localScale =
                escalaInicial *
                Mathf.Lerp(
                    1f,
                    0f,
                    t
                );

            yield return null;
        }

        if (fragmento != null)
        {
            Destroy(fragmento);
        }
    }


    // ============================================================
    // ⭕ ANILLO OPTIMIZADO
    // ============================================================

    void CrearAnilloExplosionOptimizado(
        Vector3 posicion,
        Color color,
        float tamaño)
    {
        GameObject anillo =
            new GameObject(
                "ONDA_EXPLOSION"
            );

        anillo.transform.position =
            posicion;

        LineRenderer line =
            anillo.AddComponent<
                LineRenderer
            >();

        line.useWorldSpace = true;
        line.loop = true;

        line.positionCount =
            segmentosAnillo;

        line.startWidth =
            grosorAnillo * tamaño;

        line.endWidth =
            grosorAnillo * tamaño;

        line.numCapVertices = 2;
        line.numCornerVertices = 2;

        line.sharedMaterial =
            ObtenerMaterialCache(
                color
            );

        StartCoroutine(
            AnimarAnilloExplosionOptimizado(
                anillo,
                line,
                posicion,
                tamaño
            )
        );
    }


    // ============================================================
    // ⭕ ANIMAR ANILLO
    // ============================================================

    IEnumerator AnimarAnilloExplosionOptimizado(
        GameObject anillo,
        LineRenderer line,
        Vector3 posicion,
        float tamaño)
    {
        Camera cam =
            Camera.main;

        if (cam == null)
        {
            Destroy(anillo);
            yield break;
        }

        float tiempo = 0f;

        int segmentos =
            Mathf.Max(
                segmentosAnilloFinal,
                12
            );

        while (
            tiempo < duracionAnillo &&
            anillo != null
        )
        {
            tiempo += Time.deltaTime;

            float t =
                Mathf.Clamp01(
                    tiempo /
                    Mathf.Max(
                        duracionAnillo,
                        0.001f
                    )
                );

            float radio =
                Mathf.Lerp(
                    tamaño * 0.03f,
                    tamaño * tamañoAnillo,
                    t
                );

            Vector3 derecha =
                cam.transform.right;

            Vector3 arriba =
                cam.transform.up;

            for (
                int i = 0;
                i < segmentos;
                i++
            )
            {
                float angulo =
                    i /
                    (float)segmentos *
                    Mathf.PI *
                    2f;

                Vector3 punto =
                    posicion +

                    derecha *
                    Mathf.Cos(
                        angulo
                    ) *
                    radio +

                    arriba *
                    Mathf.Sin(
                        angulo
                    ) *
                    radio;

                line.SetPosition(
                    i,
                    punto
                );
            }

            float alpha =
                Mathf.Lerp(
                    1f,
                    0f,
                    t
                );

            line.startWidth =
                grosorAnillo *
                tamaño *
                alpha;

            line.endWidth =
                grosorAnillo *
                tamaño *
                alpha;

            yield return null;
        }

        if (anillo != null)
        {
            Destroy(anillo);
        }
    }


    // ============================================================
    // ⚡ RAYO OPTIMIZADO
    // ============================================================

    void CrearRayoExplosionOptimizado(
        Vector3 posicion,
        Color color,
        float tamaño)
    {
        GameObject rayo =
            new GameObject(
                "RAYO_EXPLOSION"
            );

        LineRenderer line =
            rayo.AddComponent<
                LineRenderer
            >();

        line.positionCount = 5;
        line.useWorldSpace = true;

        line.startWidth =
            grosorRayos * tamaño;

        line.endWidth = 0f;

        line.sharedMaterial =
            ObtenerMaterialCache(
                Color.Lerp(
                    color,
                    Color.white,
                    0.5f
                )
            );

        Vector3 direccion =
            Random.onUnitSphere;

        if (!Vector3Valido(direccion))
        {
            direccion = Vector3.up;
        }

        direccion.Normalize();

        float longitud =
            Random.Range(
                tamaño * 0.5f,
                tamaño * longitudRayos
            );

        Vector3 inicio =
            posicion;

        Vector3 final =
            posicion +
            direccion *
            longitud;

        Vector3 perpendicular =
            Vector3.Cross(
                direccion,
                Random.onUnitSphere
            );

        if (
            !Vector3Valido(perpendicular) ||
            perpendicular.sqrMagnitude < 0.001f
        )
        {
            perpendicular =
                Vector3.Cross(
                    direccion,
                    Vector3.up
                );
        }

        perpendicular.Normalize();

        float zigzag =
            tamaño *
            Random.Range(
                0.04f,
                0.15f
            );

        Vector3 p1 =
            Vector3.Lerp(
                inicio,
                final,
                0.25f
            ) +
            perpendicular *
            zigzag;

        Vector3 p2 =
            Vector3.Lerp(
                inicio,
                final,
                0.5f
            ) -
            perpendicular *
            zigzag;

        Vector3 p3 =
            Vector3.Lerp(
                inicio,
                final,
                0.75f
            ) +
            perpendicular *
            zigzag;

        line.SetPosition(0, inicio);
        line.SetPosition(1, p1);
        line.SetPosition(2, p2);
        line.SetPosition(3, p3);
        line.SetPosition(4, final);

        StartCoroutine(
            AnimarRayoExplosion(
                rayo,
                line,
                tamaño
            )
        );
    }


    // ============================================================
    // ⚡ ANIMAR RAYO
    // ============================================================

    IEnumerator AnimarRayoExplosion(
        GameObject rayo,
        LineRenderer line,
        float tamaño)
    {
        float tiempo = 0f;

        float duracion =
            Random.Range(
                0.10f,
                0.30f
            );

        while (
            tiempo < duracion &&
            rayo != null
        )
        {
            tiempo += Time.deltaTime;

            float t =
                Mathf.Clamp01(
                    tiempo /
                    duracion
                );

            line.startWidth =
                grosorRayos *
                tamaño *
                Mathf.Lerp(
                    1f,
                    0f,
                    t
                );

            yield return null;
        }

        if (rayo != null)
        {
            Destroy(rayo);
        }
    }
}