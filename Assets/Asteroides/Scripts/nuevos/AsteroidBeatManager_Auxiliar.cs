using UnityEngine;
using System.Collections;

public partial class AsteroidBeatManager
{
    // ============================================================
    // ✨ CACHE DURACIÓN PARTICULAS
    // ============================================================

    void PrepararCacheDuracionParticulas()
    {
        PrepararDuracionParticula(prefabParticulasRojo);
        PrepararDuracionParticula(prefabParticulasAzul);
        PrepararDuracionParticula(prefabParticulasAmarillo);
        PrepararDuracionParticula(prefabParticulasMorado);
    }


    void PrepararDuracionParticula(
        GameObject prefab)
    {
        if (prefab == null)
            return;

        if (duracionParticulasCache.ContainsKey(prefab))
            return;

        float tiempo =
            tiempoDestruirParticulas;

        ParticleSystem[] sistemas =
            prefab.GetComponentsInChildren<
                ParticleSystem
            >(true);

        if (
            sistemas != null &&
            sistemas.Length > 0
        )
        {
            float mayorDuracion = 0f;

            foreach (
                ParticleSystem sistema
                in sistemas)
            {
                if (sistema == null)
                    continue;

                ParticleSystem.MainModule main =
                    sistema.main;

                float duracion =
                    main.duration;

                float lifetime =
                    main.startLifetime.constantMax;

                mayorDuracion =
                    Mathf.Max(
                        mayorDuracion,
                        duracion + lifetime
                    );
            }

            tiempo =
                Mathf.Max(
                    tiempo,
                    mayorDuracion + 0.25f
                );
        }

        duracionParticulasCache.Add(
            prefab,
            tiempo
        );
    }


    // ============================================================
    // 🔄 REGENERAR
    // ============================================================

    IEnumerator RegenerarAsteroide(
        EstadoAsteroide estado,
        Vector3 escala)
    {
        if (
            estado == null ||
            estado.objeto == null
        )
        {
            yield break;
        }

        // Durante el final está completamente bloqueada la regeneración.
        if (bloquearRegeneracion || finalIniciado || juegoTerminado)
        {
            estado.regenerando = false;
            SetRenderers(estado.objeto, false);
            yield break;
        }

        GameObject asteroide =
            estado.objeto;

        escala =
            EscalaSegura(
                escala
            );

        float tiempo = 0f;

        asteroide.transform.localScale =
            escala * 0.05f;

        while (
            tiempo < duracionRegeneracion &&
            asteroide != null &&
            !bloquearRegeneracion &&
            !finalIniciado &&
            !juegoTerminado
        )
        {
            tiempo += Time.deltaTime;

            float t =
                Mathf.Clamp01(
                    tiempo /
                    Mathf.Max(
                        duracionRegeneracion,
                        0.001f
                    )
                );

            float suave =
                Mathf.SmoothStep(
                    0f,
                    1f,
                    t
                );

            float factor =
                Mathf.Lerp(
                    0.05f,
                    1f,
                    suave
                );

            asteroide.transform.localScale =
                escala * factor;

            yield return null;
        }

        if (asteroide != null)
        {
            asteroide.transform.localScale =
                escala;
        }
    }


    // ============================================================
    // 🔊 SONIDO JUGADOR 1
    // ============================================================

    void SonidoJugador1()
    {
        if (audioSource == null)
            return;

        if (sonidoJugador1 == null)
            return;

        audioSource.PlayOneShot(
            sonidoJugador1
        );
    }


    // ============================================================
    // 🔊 SONIDO JUGADOR 2
    // ============================================================

    void SonidoJugador2()
    {
        if (audioSource == null)
            return;

        if (sonidoJugador2 == null)
            return;

        audioSource.PlayOneShot(
            sonidoJugador2
        );
    }


    // ============================================================
    // 📏 TAMAÑO EXPLOSIÓN
    // ============================================================

    float ObtenerTamañoExplosion(
        Vector3 escala)
    {
        escala =
            EscalaSegura(
                escala
            );

        float tamaño =
            Mathf.Max(
                Mathf.Abs(escala.x),
                Mathf.Abs(escala.y),
                Mathf.Abs(escala.z)
            );

        if (
            float.IsNaN(tamaño) ||
            float.IsInfinity(tamaño)
        )
        {
            tamaño = 1f;
        }

        tamaño =
            Mathf.Max(
                tamaño,
                tamañoExplosion
            );

        return Mathf.Clamp(
            tamaño,
            0.4f,
            3f
        );
    }


    // ============================================================
    // 🛡️ VALIDAR NÚMERO
    // ============================================================

    bool EsNumeroValido(
        float valor)
    {
        return
            !float.IsNaN(valor) &&
            !float.IsInfinity(valor);
    }


    // ============================================================
    // 🛡️ VALIDAR VECTOR
    // ============================================================

    bool Vector3Valido(
        Vector3 vector)
    {
        return
            EsNumeroValido(vector.x) &&
            EsNumeroValido(vector.y) &&
            EsNumeroValido(vector.z);
    }


    // ============================================================
    // 🛡️ VECTOR SEGURO
    // ============================================================

    Vector3 Vector3Segura(
        Vector3 vector,
        Vector3 respaldo)
    {
        if (!Vector3Valido(vector))
        {
            return respaldo;
        }

        return vector;
    }


    // ============================================================
    // 🛡️ ESCALA SEGURA
    // ============================================================

    Vector3 EscalaSegura(
        Vector3 escala)
    {
        if (!Vector3Valido(escala))
        {
            return Vector3.one;
        }

        if (
            Mathf.Abs(escala.x) < 0.0001f ||
            Mathf.Abs(escala.y) < 0.0001f ||
            Mathf.Abs(escala.z) < 0.0001f
        )
        {
            return Vector3.one;
        }

        return escala;
    }


    // ============================================================
    // 🛡️ ROTACIÓN SEGURA
    // ============================================================

    Quaternion RotacionSegura(
        Quaternion rotacion)
    {
        if (
            float.IsNaN(rotacion.x) ||
            float.IsNaN(rotacion.y) ||
            float.IsNaN(rotacion.z) ||
            float.IsNaN(rotacion.w)
        )
        {
            return Quaternion.identity;
        }

        if (
            float.IsInfinity(rotacion.x) ||
            float.IsInfinity(rotacion.y) ||
            float.IsInfinity(rotacion.z) ||
            float.IsInfinity(rotacion.w)
        )
        {
            return Quaternion.identity;
        }

        return rotacion;
    }


    // ============================================================
    // 🧠 PREPARAR ASTEROIDES
    // ============================================================

    void PrepararAsteroides()
    {
        PrepararLista(
            asteroidesRojos,
            "rojo"
        );

        PrepararLista(
            asteroidesAzules,
            "azul"
        );

        PrepararLista(
            asteroidesAmarillos,
            "amarillo"
        );

        PrepararLista(
            asteroidesMorados,
            "morado"
        );
    }


    // ============================================================
    // 📦 PREPARAR LISTA
    // ============================================================

    void PrepararLista(
        GameObject[] lista,
        string color)
    {
        if (lista == null)
            return;

        foreach (
            GameObject asteroide
            in lista)
        {
            if (asteroide == null)
                continue;

            Renderer r =
                asteroide.GetComponentInChildren<
                    Renderer
                >();

            if (r != null)
            {
                r.material =
                    new Material(
                        r.material
                    );

                if (
                    r.material.HasProperty(
                        "_EmissionColor"
                    )
                )
                {
                    r.material.EnableKeyword(
                        "_EMISSION"
                    );
                }
            }

            if (
                !Vector3Valido(
                    asteroide.transform.localScale
                )
            )
            {
                asteroide.transform.localScale =
                    Vector3.one;
            }

            EstadoAsteroide estado =
                new EstadoAsteroide();

            estado.objeto =
                asteroide;

            estado.color =
                color;

            estado.activoBeat = false;
            estado.explotando = false;
            estado.regenerando = false;

            estado.escalaOriginal =
                EscalaSegura(
                    asteroide.transform.localScale
                );

            estado.posicionOriginal =
                Vector3Segura(
                    asteroide.transform.position,
                    Vector3.zero
                );

            estado.rotacionOriginal =
                RotacionSegura(
                    asteroide.transform.rotation
                );

            estado.renderer = r;

            // Cacheamos TODOS los renderers una sola vez.
            // SetRenderers ya no necesita GetComponentsInChildren()
            // cada vez que un asteroide aparece/desaparece.
            estado.renderersCache =
                asteroide.GetComponentsInChildren<
                    Renderer
                >(true);

            estado.material =
                r != null
                ? r.material
                : null;

            estado.colorBase =
                ObtenerColor(
                    color
                );

            estado.emisionOriginal =
                Color.black;

            if (estado.material != null)
            {
                if (
                    estado.material.HasProperty(
                        "_BaseColor"
                    )
                )
                {
                    estado.colorBase =
                        estado.material.GetColor(
                            "_BaseColor"
                        );
                }
                else if (
                    estado.material.HasProperty(
                        "_Color"
                    )
                )
                {
                    estado.colorBase =
                        estado.material.GetColor(
                            "_Color"
                        );
                }

                if (
                    estado.material.HasProperty(
                        "_EmissionColor"
                    )
                )
                {
                    estado.emisionOriginal =
                        estado.material.GetColor(
                            "_EmissionColor"
                        );

                    stateMaterialEmissionEnabled(
                        estado.material
                    );
                }
            }

            if (!estados.ContainsKey(asteroide))
            {
                estados.Add(
                    asteroide,
                    estado
                );
            }
        }
    }


    // ============================================================
    // 🎨 EMISIÓN
    // ============================================================

    void stateMaterialEmissionEnabled(
        Material material)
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
}