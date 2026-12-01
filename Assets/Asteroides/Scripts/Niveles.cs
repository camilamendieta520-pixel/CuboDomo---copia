using UnityEngine;

public class AsteroideTextoDomo3D : MonoBehaviour
{
    [Header("REFERENCIAS")]
    public Transform centroDomo;
    public Camera camara;

    [Header("ESFERA DEL DOMO")]
    [Tooltip("Radio real desde el centro hasta la superficie del domo")]
    public float radioDomo = 8f;

    [Header("RECORRIDO")]
    [Tooltip("Velocidad del recorrido alrededor del domo")]
    public float velocidad = 15f;

    [Tooltip("Negativo = parte inferior del domo")]
    [Range(-89f, 89f)]
    public float latitud = -55f;

    [Header("POSICIÓN INICIAL")]
    [Tooltip("0 = posición original. 180 = lado contrario.")]
    [Range(0f, 360f)]
    public float anguloInicial = 0f;

    [Header("ORIENTACIÓN")]
    [Tooltip("Hace que el conjunto siga la curvatura de la esfera")]
    public bool pegarAEsfera = true;

    private float angulo = 0f;

    void Start()
    {
        if (centroDomo == null)
        {
            Debug.LogError("❌ AsteroideTextoDomo3D: falta asignar Centro Domo.");
            enabled = false;
            return;
        }

        if (camara == null)
            camara = Camera.main;

        angulo = anguloInicial;

        ActualizarPosicion();
    }

    void Update()
    {
        if (centroDomo == null || camara == null)
            return;

        // DERECHA → IZQUIERDA
        angulo -= velocidad * Time.deltaTime;

        if (angulo < 0f)
            angulo += 360f;

        ActualizarPosicion();
    }

    void ActualizarPosicion()
    {
        Vector3 forward = camara.transform.forward.normalized;
        Vector3 right = camara.transform.right.normalized;
        Vector3 up = camara.transform.up.normalized;

        float latRad = latitud * Mathf.Deg2Rad;
        float lonRad = angulo * Mathf.Deg2Rad;

        // MISMA TRAYECTORIA ESFÉRICA DEL TEXTO ANTERIOR
        Vector3 direccion =
            forward * Mathf.Cos(latRad) * Mathf.Cos(lonRad)
            + right * Mathf.Cos(latRad) * Mathf.Sin(lonRad)
            + up * Mathf.Sin(latRad);

        direccion.Normalize();

        // POSICIÓN SOBRE LA SUPERFICIE DEL DOMO
        transform.position =
            centroDomo.position +
            direccion * radioDomo;

        if (pegarAEsfera)
        {
            OrientarConLaEsfera(direccion, up);
        }
    }

    void OrientarConLaEsfera(
        Vector3 normalEsfera,
        Vector3 arribaCamara
    )
    {
        Vector3 normal = normalEsfera.normalized;

        // Dirección hacia afuera de la esfera
        Vector3 direccionLectura = normal;

        // Mantener el texto derecho respecto a la cámara
        Vector3 arribaTexto =
            Vector3.ProjectOnPlane(
                arribaCamara,
                normal
            );

        if (arribaTexto.sqrMagnitude < 0.001f)
        {
            arribaTexto =
                Vector3.ProjectOnPlane(
                    Vector3.up,
                    normal
                );
        }

        arribaTexto.Normalize();

        if (Vector3.Dot(
            arribaTexto,
            arribaCamara
        ) < 0f)
        {
            arribaTexto = -arribaTexto;
        }

        transform.rotation =
            Quaternion.LookRotation(
                direccionLectura,
                arribaTexto
            );
    }

    public void ReiniciarRecorrido()
    {
        angulo = anguloInicial;
        ActualizarPosicion();
    }
}