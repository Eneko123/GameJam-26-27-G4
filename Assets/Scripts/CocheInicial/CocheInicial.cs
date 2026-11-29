using UnityEngine;

public class CocheInicial : MonoBehaviour
{
    
    public float velocidad;
    public Rigidbody2D rb;
    public bool lento;
    private float division;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (lento)
            division = 18;
        else
            division = 9;
    }
    void FixedUpdate()
    {
        rb.MovePosition(rb.position +
            new Vector2(0, -velocidad / division * Time.fixedDeltaTime));
    }
    void Update()
    {
        rb.MovePosition(rb.position + new Vector2(0, -velocidad / division * Time.fixedDeltaTime));
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("EliminarCoches"))
        {
            Debug.Log("EliminarCoche");
            Destroy(gameObject);
        }
    }
}
