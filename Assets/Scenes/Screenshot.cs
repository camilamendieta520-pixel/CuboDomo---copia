
using UnityEngine;
using System.Collections;
using System.IO;

public class CapturaAsterverso : MonoBehaviour
{
    [ContextMenu("CAPTURAR IMAGEN")]
    public void CapturarImagen()
    {
        StartCoroutine(GuardarCaptura());
    }

    private IEnumerator GuardarCaptura()
    {
        yield return new WaitForEndOfFrame();

        string ruta = Path.Combine(
            System.Environment.GetFolderPath(
                System.Environment.SpecialFolder.Desktop
            ),
            "Asterverso_" +
            System.DateTime.Now.ToString("yyyyMMdd_HHmmss") +
            ".png"
        );

        ScreenCapture.CaptureScreenshot(ruta, 2);

        Debug.Log("Captura solicitada: " + ruta);
    }
}
