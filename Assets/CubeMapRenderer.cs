using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CubemapRenderer : MonoBehaviour
{
    public RenderTexture cubemap;
    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        if (cubemap != null)
        {
            // Renderiza la escena en las 6 caras del cubemap
            cam.RenderToCubemap(cubemap);
        }
    }
}