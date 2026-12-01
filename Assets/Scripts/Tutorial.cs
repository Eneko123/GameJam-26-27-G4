using UnityEngine;
using UnityEngine.UI;

public class Tutorial : MonoBehaviour
{
    public Sprite[] frames;
    public float fps = 2f;

    private Image img;
    private float t;

    void Awake() { img = GetComponent<Image>(); }

    void OnEnable()
    {
        t = 0f;
        if (frames.Length > 0) img.sprite = frames[0];
    }

    float timer = 0;
    void Start()
    {
        gameObject.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        if (frames.Length == 0) return;
        t += Time.unscaledDeltaTime;
        int i = (int)(t * fps) % frames.Length;
        img.sprite = frames[i];

        timer += Time.deltaTime;
        if (timer > 3f)
        {
            gameObject.SetActive(false);
        }
    }
}
