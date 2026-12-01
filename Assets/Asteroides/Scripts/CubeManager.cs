using UnityEngine;
using System.Collections;

public class CubeManager : MonoBehaviour
{
    public GameObject[] cubosRojos;
    public GameObject[] cubosVerdes;
    public GameObject[] cubosMorados;

    public GameObject cuboActual;
    public string colorActual;

    public float escalaNormal = 1.5f;
    public float escalaBeat = 2.3f;

    public ParticleSystem particulasAcierto;

    private bool activo = false;
    private PlayerInput playerInput;

    void Start()
    {
        playerInput = FindObjectOfType<PlayerInput>();

        PrepararLista(cubosRojos);
        PrepararLista(cubosVerdes);
        PrepararLista(cubosMorados);
    }

    void PrepararLista(GameObject[] lista)
    {
        foreach (GameObject c in lista)
        {
            Renderer r = c.GetComponent<Renderer>();
            r.material = new Material(r.material);
            r.material.EnableKeyword("_EMISSION");
            r.material.SetColor("_EmissionColor", Color.black);
            c.transform.localScale = Vector3.one * escalaNormal;
        }
    }

    public void ActivarBeat()
    {
        if (activo) return;
        if (playerInput == null) return;
        if (!playerInput.enabled) return;

        activo = true;

        ApagarTodos();

        int colorRandom = Random.Range(0, 3);

        if (colorRandom == 0)
        {
            cuboActual = cubosRojos[Random.Range(0, cubosRojos.Length)];
            colorActual = "rojo";
        }
        else if (colorRandom == 1)
        {
            cuboActual = cubosVerdes[Random.Range(0, cubosVerdes.Length)];
            colorActual = "verde";
        }
        else
        {
            cuboActual = cubosMorados[Random.Range(0, cubosMorados.Length)];
            colorActual = "morado";
        }

        playerInput.NuevoBeat();

        StartCoroutine(AnimarCubo(cuboActual));
    }

    IEnumerator AnimarCubo(GameObject cubo)
    {
        Renderer r = cubo.GetComponent<Renderer>();

        Color colorNeon = Color.white;

        if (colorActual == "rojo") colorNeon = Color.red;
        else if (colorActual == "verde") colorNeon = Color.green;
        else colorNeon = new Color(0.6f, 0f, 1f);

        r.material.SetColor("_EmissionColor", colorNeon * 25f);
        cubo.transform.localScale = Vector3.one * escalaBeat;

        yield return new WaitForSeconds(0.18f);

        r.material.SetColor("_EmissionColor", Color.black);
        cubo.transform.localScale = Vector3.one * escalaNormal;

        activo = false;
        cuboActual = null;
    }

    void ApagarTodos()
    {
        foreach (GameObject c in cubosRojos)
            c.GetComponent<Renderer>().material.SetColor("_EmissionColor", Color.black);

        foreach (GameObject c in cubosVerdes)
            c.GetComponent<Renderer>().material.SetColor("_EmissionColor", Color.black);

        foreach (GameObject c in cubosMorados)
            c.GetComponent<Renderer>().material.SetColor("_EmissionColor", Color.black);
    }

    // 🔥 AHORA RECIBE QUIÉN ACERTÓ
    public void AciertoVisual(int jugador)
    {
        if (cuboActual == null) return;

        Renderer r = cuboActual.GetComponent<Renderer>();

        Color colorImpacto = (jugador == 1) ? Color.cyan : Color.magenta;

        r.material.SetColor("_EmissionColor", colorImpacto * 40f);

        if (particulasAcierto != null)
        {
            particulasAcierto.transform.position = cuboActual.transform.position;
            particulasAcierto.Play();
        }
    }
}