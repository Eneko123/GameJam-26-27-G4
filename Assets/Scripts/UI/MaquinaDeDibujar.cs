
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class EfectoMaquinaDeDibujos : MonoBehaviour
{
    public Image[] imagenesACambiar = new Image[4];

    public Sprite[] dibujos = new Sprite[4];

    public float velocidad = 1f;

    void Start()
    {
        StartCoroutine(MostrarImagen());
    }

    IEnumerator MostrarImagen()
    {
        for (int i = 0; i < dibujos.Length; i++)
        {
            imagenesACambiar[i].sprite = dibujos[i];

            yield return new WaitForSeconds(velocidad);
        }

        yield return new WaitForSeconds(1.5f);
    SceneManager.LoadScene("EscenaPrincipal");
    }
}
