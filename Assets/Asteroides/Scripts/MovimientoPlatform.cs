using UnityEngine;

public class PlataformaGiro : MonoBehaviour
{
    [Header("GIRO EN EJE Z")]
    public float velocidadGiro = 10f;

    void Update()
    {
        transform.Rotate(
            0f,
            0f,
            velocidadGiro * Time.deltaTime
        );
    }
}