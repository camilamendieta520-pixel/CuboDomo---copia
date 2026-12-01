using UnityEngine;

public partial class AsteroidBeatManager
{
    // ============================================================
    // 🎨 PREPARAR MATERIALES CACHE
    // ============================================================

    void PrepararMaterialesFX()
    {
        if (materialExplosion == null)
        {
            Debug.LogError(
                "❌ No asignaste Material Explosion."
            );

            return;
        }

        materialRojo =
            CrearMaterialBase(
                ObtenerColor("rojo")
            );

        materialAzul =
            CrearMaterialBase(
                ObtenerColor("azul")
            );

        materialAmarillo =
            CrearMaterialBase(
                ObtenerColor("amarillo")
            );

        materialMorado =
            CrearMaterialBase(
                ObtenerColor("morado")
            );

        materialBlanco =
            CrearMaterialBase(
                Color.white * 15f
            );
    }


    // ============================================================
    // 🎨 CREAR MATERIAL BASE
    // ============================================================

    Material CrearMaterialBase(
        Color color)
    {
        if (materialExplosion == null)
            return null;

        Material material =
            new Material(
                materialExplosion
            );

        AplicarColorMaterial(
            material,
            color
        );

        return material;
    }


    // ============================================================
    // 🎨 MATERIAL CACHE
    // ============================================================

    Material ObtenerMaterialCache(
        Color color)
    {
        // Colores principales
        if (EsColorSimilar(
            color,
            ObtenerColor("rojo")))
        {
            return materialRojo;
        }

        if (EsColorSimilar(
            color,
            ObtenerColor("azul")))
        {
            return materialAzul;
        }

        if (EsColorSimilar(
            color,
            ObtenerColor("amarillo")))
        {
            return materialAmarillo;
        }

        if (EsColorSimilar(
            color,
            ObtenerColor("morado")))
        {
            return materialMorado;
        }

        // Blanco
        if (
            color.r > 10f &&
            color.g > 10f &&
            color.b > 10f
        )
        {
            return materialBlanco;
        }

        // Un solo material adicional
        if (materialCacheGeneral == null)
        {
            materialCacheGeneral =
                CrearMaterialBase(
                    color
                );
        }

        return materialCacheGeneral;
    }


    // ============================================================
    // 🎨 COMPARAR COLOR
    // ============================================================

    bool EsColorSimilar(
        Color a,
        Color b)
    {
        return
            Mathf.Abs(a.r - b.r) < 0.15f &&
            Mathf.Abs(a.g - b.g) < 0.15f &&
            Mathf.Abs(a.b - b.b) < 0.15f;
    }


    // ============================================================
    // 🎨 APLICAR MATERIAL
    // ============================================================

    void AplicarColorMaterial(
        Material material,
        Color color)
    {
        if (material == null)
            return;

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
                "_Color"
            )
        )
        {
            material.SetColor(
                "_Color",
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
                color
            );
        }
    }


    // ============================================================
    // 🎨 RESTAURAR MATERIAL
    // ============================================================

    void RestaurarMaterial(
        EstadoAsteroide estado)
    {
        if (estado == null)
            return;

        if (
            estado.material != null &&
            estado.material.HasProperty(
                "_EmissionColor"
            )
        )
        {
            estado.material.SetColor(
                "_EmissionColor",
                estado.emisionOriginal
            );
        }
    }


    // ============================================================
    // 👁️ RENDERERS
    // ============================================================

    void SetRenderers(
        GameObject objeto,
        bool estado)
    {
        if (objeto == null)
            return;

        EstadoAsteroide estadoAsteroide = null;

        if (!estados.TryGetValue(
            objeto,
            out estadoAsteroide))
        {
            return;
        }

        Renderer[] renderers =
            estadoAsteroide.renderersCache;

        if (renderers == null)
            return;

        for (int i = 0; i < renderers.Length; i++)
        {
            Renderer r = renderers[i];

            if (r != null)
            {
                r.enabled = estado;
            }
        }
    }


    // ============================================================
    // 🚫 COLLIDER
    // ============================================================

    void DestroyCollider(
        GameObject objeto)
    {
        if (objeto == null)
            return;

        Collider c =
            objeto.GetComponent<
                Collider
            >();

        if (c != null)
        {
            Destroy(c);
        }
    }


    // ============================================================
    // 🎨 COLORES
    // ============================================================

    Color ObtenerColor(
        string color)
    {
        switch (color)
        {
            case "rojo":

                return new Color(
                    1f,
                    0.015f,
                    0.01f
                );

            case "azul":

                return new Color(
                    0.01f,
                    0.35f,
                    1f
                );

            case "amarillo":

                return new Color(
                    1f,
                    0.65f,
                    0.01f
                );

            case "morado":

                return new Color(
                    0.7f,
                    0.01f,
                    1f
                );
        }

        return Color.white;
    }
}