using UnityEngine;

public class ContarPedal : MonoBehaviour
{
    [SerializeField] private float gameDuration = 10f;
    private int contador = 0; // Variable para almacenar el contador
    private int pedalesMax = 40; // Variable para almacenar el número máximo de pedaleadas
    private int pedalesMin = 15; // Variable para almacenar el número mínimo de pedaleadas

    void Start()
    {
        contador = 0;
        int pedaleadas = Random.Range(pedalesMin, pedalesMax + 1); // Generar un número aleatorio de pedaleadas entre pedalesMin y pedalesMax

        if (Input.GetMouseButtonDown(0))
        {
            contador++;
            if (contador >= pedaleadas)
            {
                Debug.Log("El pedal se desatasca");
            }
        }
    }
    
}
