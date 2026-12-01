
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class EfectoMaquinaDeEscribir : MonoBehaviour
{
    public TextMeshProUGUI textoUI;
    public Image imagenACambiar;

    public Sprite[] dibujos = new Sprite[5];

    public float velocidadTexto = 0.05f;
    public float velocidadImagen = 0.1f;
    public float pausaEntreMensajes = 1.5f;

    public AudioSource audioSource;
    public AudioClip sonidoTecla;

    private string[] mensajes =
    {
        "Parece un dia mas utilizando tu Pesla...",
        "pero te das cuenta de que...",
        "esto no deberia funcionar asi",
        "TU KESLA DE ULTIMA GENERACION HA SIDO",
        "¡HACKEADO!"
    };

    void Start()
    {
        StartCoroutine(MostrarSecuencia());
    }

    IEnumerator MostrarSecuencia()
    {
        for (int i = 0; i < mensajes.Length; i++)
        {
            // Cambiar la imagen correspondiente al mensaje
            if (i < dibujos.Length && dibujos[i] != null)
            {
                imagenACambiar.sprite = dibujos[i];
            }

            // Escribir el mensaje letra a letra
            textoUI.text = "";

            foreach (char letra in mensajes[i])
            {
                textoUI.text += letra;

                if (!char.IsWhiteSpace(letra) &&
                    audioSource != null &&
                    sonidoTecla != null)
                {
                    audioSource.PlayOneShot(sonidoTecla);
                }

                yield return new WaitForSeconds(velocidadTexto);
            }

            // Esperar antes del siguiente mensaje
            yield return new WaitForSeconds(pausaEntreMensajes);
        }

        SceneManager.LoadScene("EscenaPrincipal");
    }
}
