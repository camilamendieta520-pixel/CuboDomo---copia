using UnityEngine;
using System.Collections;

public class AudioUnaVez : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;

    public static bool BloqueandoEntrada { get; private set; }

    private static bool yaReproducido = false;

    private IEnumerator Start()
    {
        if (yaReproducido || audioSource == null)
            yield break;

        BloqueandoEntrada = true;
        yaReproducido = true;

        audioSource.loop = false;
        audioSource.Play();

        yield return new WaitWhile(() => audioSource.isPlaying);

        BloqueandoEntrada = false;
    }
}