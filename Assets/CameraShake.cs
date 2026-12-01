using UnityEngine;
using System.Collections;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance;

    [Header("Shake")]
    [SerializeField] private float intensidad = 0.15f;
    [SerializeField] private float duracion = 0.12f;

    private Vector3 posicionInicial;
    private Coroutine shakeActual;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        posicionInicial = transform.localPosition;
    }

    public void Shake()
    {
        if (shakeActual != null)
            StopCoroutine(shakeActual);

        shakeActual = StartCoroutine(ShakeCoroutine());
    }

    private IEnumerator ShakeCoroutine()
    {
        float tiempo = 0f;

        while (tiempo < duracion)
        {
            Vector3 offset = Random.insideUnitSphere * intensidad;
            offset.z = 0f;

            transform.localPosition = posicionInicial + offset;

            tiempo += Time.deltaTime;

            yield return null;
        }

        transform.localPosition = posicionInicial;
        shakeActual = null;
    }
}