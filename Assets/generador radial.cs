using UnityEngine;

public class GeneradorRadial : MonoBehaviour
{
    [Header("Configuración del Generador")]
    [Tooltip("Arrastra aquí tu prefab (Esfera 3D o Sprite circular)")]
    public GameObject prefabCirculo;

    public float tiempoEntreSpawns = 0.2f; // Cada cuánto nace un círculo
    public float velocidadParticula = 15f; // Qué tan rápido viajan al horizonte
    public float tiempoDeVida = 4f;        // A los cuántos segundos se borran

    private float temporizador;

    void Update()
    {
        temporizador += Time.deltaTime;

        // Cuando el temporizador alcanza el límite, disparamos un círculo
        if (temporizador >= tiempoEntreSpawns)
        {
            Generar();
            temporizador = 0f;
        }
    }

    void Generar()
    {
        // 1. Instanciar el círculo exactamente donde esté este Generador
        GameObject nuevoCirculo = Instantiate(prefabCirculo, transform.position, Quaternion.identity);

        // 2. Calcular la dirección radial
        // Random.onUnitSphere genera un vector que apunta desde el centro hacia cualquier lado en 360 grados
        Vector3 direccionRadial = Random.onUnitSphere;

        // 3. Inyectarle el script de movimiento y pasarle las variables
        MovimientoRadial mov = nuevoCirculo.AddComponent<MovimientoRadial>();
        mov.direccion = direccionRadial;
        mov.velocidad = velocidadParticula;

        // 4. Autodestrucción para limpiar memoria y no colapsar la escena
        Destroy(nuevoCirculo, tiempoDeVida);
    }
}

// --- CLASE DE MOVIMIENTO (Se añade automáticamente a cada círculo) ---
public class MovimientoRadial : MonoBehaviour
{
    public Vector3 direccion;
    public float velocidad;

    void Update()
    {
        // Moverse constantemente hacia afuera
        transform.Translate(direccion * velocidad * Time.deltaTime, Space.World);
    }
}