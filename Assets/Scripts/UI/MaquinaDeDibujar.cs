
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class EfectoMaquinaDeDibujos : MonoBehaviour
{
    public Image imagenACambiar;
    public Sprite[] dibujos = new Sprite[5];

    public float velocidad = 1f;

    void Start()
    {
        StartCoroutine(MostrarImagen());
    }

    IEnumerator MostrarImagen()
    {
        for (int i = 0; i < dibujos.Length; i++)
        {
            imagenACambiar.sprite = dibujos[i];

            yield return new WaitForSeconds(velocidad);
        }

        yield return new WaitForSeconds(1.5f);
    }
}
