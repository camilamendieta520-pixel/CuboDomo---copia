using UnityEngine;
using TMPro;

[RequireComponent(typeof(TextMeshPro))]
public class GanadorDomo3D : MonoBehaviour
{
    // ============================================================
    // REFERENCIAS
    // ============================================================

    [Header("REFERENCIAS")]

    public Transform centroDomo;

    public Camera camara;


    // ============================================================
    // ESFERA
    // ============================================================

    [Header("ESFERA DEL DOMO")]

    [Tooltip("Radio real desde el centro hasta la superficie del domo")]
    public float radioDomo = 8f;


    // ============================================================
    // RECORRIDO
    // ============================================================

    [Header("RECORRIDO ESFÉRICO")]

    [Tooltip("Velocidad del recorrido")]
    public float velocidad = 15f;

    [Tooltip("Negativo = parte inferior del domo")]
    [Range(-89f, 89f)]
    public float latitud = -55f;


    // ============================================================
    // POSICIÓN INICIAL
    // ============================================================

    [Header("POSICIÓN INICIAL")]

    [Tooltip(
        "0 = posición original. " +
        "180 = lado contrario del domo."
    )]
    [Range(0f, 360f)]
    public float anguloInicial = 0f;


    // ============================================================
    // ORIENTACIÓN
    // ============================================================

    [Header("ORIENTACIÓN")]

    public bool pegarAEsfera = true;


    // ============================================================
    // ESTADO
    // ============================================================

    private float angulo = 0f;


    // ============================================================
    // START
    // ============================================================

    void Start()
    {
        // --------------------------------------------------------
        // COMPROBAR CENTRO DEL DOMO
        // --------------------------------------------------------

        if (centroDomo == null)
        {
            Debug.LogError(
                "❌ GanadorDomo3D: falta asignar Centro Domo."
            );

            enabled = false;

            return;
        }


        // --------------------------------------------------------
        // OBTENER CÁMARA
        // --------------------------------------------------------

        if (camara == null)
        {
            camara = Camera.main;
        }


        // --------------------------------------------------------
        // POSICIÓN INICIAL
        // --------------------------------------------------------

        angulo =
            anguloInicial;


        ActualizarPosicion();
    }


    // ============================================================
    // UPDATE
    // ============================================================

    void Update()
    {
        if (centroDomo == null)
            return;


        // ========================================================
        // RECORRIDO DERECHA → IZQUIERDA
        // ========================================================

        angulo -=
            velocidad *
            Time.deltaTime;


        // ========================================================
        // MANTENER ÁNGULO ENTRE 0 Y 360
        // ========================================================

        if (angulo < 0f)
        {
            angulo += 360f;
        }


        // ========================================================
        // ACTUALIZAR
        // ========================================================

        ActualizarPosicion();
    }


    // ============================================================
    // POSICIÓN SOBRE LA ESFERA
    // ============================================================

    void ActualizarPosicion()
    {
        if (camara == null)
            return;


        // ========================================================
        // EJES DE LA CÁMARA
        // ========================================================

        Vector3 forward =
            camara.transform.forward.normalized;

        Vector3 right =
            camara.transform.right.normalized;

        Vector3 up =
            camara.transform.up.normalized;


        // ========================================================
        // CONVERTIR ÁNGULOS
        // ========================================================

        float latRad =
            latitud *
            Mathf.Deg2Rad;

        float lonRad =
            angulo *
            Mathf.Deg2Rad;


        // ========================================================
        // COORDENADAS ESFÉRICAS
        // ========================================================

        Vector3 direccion =
            forward *
            Mathf.Cos(latRad) *
            Mathf.Cos(lonRad)

            +

            right *
            Mathf.Cos(latRad) *
            Mathf.Sin(lonRad)

            +

            up *
            Mathf.Sin(latRad);


        // ========================================================
        // NORMALIZAR
        // ========================================================

        direccion.Normalize();


        // ========================================================
        // POSICIÓN SOBRE EL DOMO
        // ========================================================

        transform.position =
            centroDomo.position +
            direccion *
            radioDomo;


        // ========================================================
        // ORIENTACIÓN
        // ========================================================

        if (pegarAEsfera)
        {
            OrientarTexto(
                direccion,
                up
            );
        }
    }


    // ============================================================
    // ORIENTACIÓN DEL TEXTO
    // ============================================================

    void OrientarTexto(
        Vector3 normalEsfera,
        Vector3 arribaCamara
    )
    {
        // ========================================================
        // NORMAL DE LA SUPERFICIE
        // ========================================================

        Vector3 normal =
            normalEsfera.normalized;


        // ========================================================
        // DIRECCIÓN DE LECTURA
        // ========================================================
        //
        // Esta es la orientación que ya comprobamos que funciona.
        //
        // ========================================================

        Vector3 direccionLectura =
            normal;


        // ========================================================
        // ARRIBA DEL TEXTO
        // ========================================================

        Vector3 arribaTexto =
            Vector3.ProjectOnPlane(
                arribaCamara,
                normal
            );


        // ========================================================
        // SEGURIDAD
        // ========================================================

        if (arribaTexto.sqrMagnitude < 0.001f)
        {
            arribaTexto =
                Vector3.ProjectOnPlane(
                    Vector3.up,
                    normal
                );
        }


        arribaTexto.Normalize();


        // ========================================================
        // ASEGURAR ORIENTACIÓN VERTICAL
        // ========================================================

        if (
            Vector3.Dot(
                arribaTexto,
                arribaCamara
            ) < 0f
        )
        {
            arribaTexto =
                -arribaTexto;
        }


        // ========================================================
        // ROTACIÓN FINAL
        // ========================================================

        transform.rotation =
            Quaternion.LookRotation(
                direccionLectura,
                arribaTexto
            );
    }


    // ============================================================
    // REINICIAR RECORRIDO
    // ============================================================

    public void ReiniciarRecorrido()
    {
        angulo =
            anguloInicial;

        ActualizarPosicion();
    }
}