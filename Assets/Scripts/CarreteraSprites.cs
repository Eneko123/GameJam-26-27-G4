using System.Text.RegularExpressions;
using UnityEngine;
#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
#endif

public class CarreteraSprites : MonoBehaviour
{
    [Header("Carga automática (solo editor)")]
    public Texture2D hoja;          // la imagen original ya dividida en sprites
    public bool invertir = false;   // marca esto si la carretera se mueve al revés

    [Header("Animación")]
    public Sprite[] frames;
    public float fps = 2f;
    public int desfase = 0;         // frame con el que empieza ESTE objeto

    private SpriteRenderer sr;
    private float fase;     // frames recorridos (con decimales)

    void Awake() { sr = GetComponent<SpriteRenderer>(); }

    void OnEnable()
    {
        fase = 0f;
        Mostrar();
    }

    void Update()
    {
        if (frames.Length == 0 || gameManager.instance == null) return;

        float alturaTira = sr.bounds.size.y;    // altura de una tira en unidades de mundo
        float tirasPorSegundo = gameManager.instance.VelocidadMundo / alturaTira;

        fase += tirasPorSegundo * Time.deltaTime;   // se congela con la pausa
        fase %= frames.Length;
        Mostrar();
    }

    void Mostrar()
    {
        if (frames.Length == 0) return;
        int n = frames.Length;
        int paso = Mathf.FloorToInt(fase);
        if (invertir) paso = -paso;
        int i = ((paso + desfase) % n + n) % n;
        sr.sprite = frames[i];
    }

    static int Numero(string nombre)
    {
        Match m = Regex.Match(nombre, @"(\d+)$");
        return m.Success ? int.Parse(m.Groups[1].Value) : 0;
    }

    // Se usa desde el menú contextual de UNO de los objetos
    [ContextMenu("Configurar TODOS los hermanos (frames + desfase)")]
    void ConfigurarHermanos()
    {
#if UNITY_EDITOR
        if (hoja == null) { Debug.LogWarning("Arrastra la imagen original al campo 'Hoja'."); return; }

        string ruta = AssetDatabase.GetAssetPath(hoja);

        // Sprites ordenados de ABAJO a ARRIBA según su posición en la imagen
        Sprite[] orden = AssetDatabase.LoadAllAssetsAtPath(ruta)
                                      .OfType<Sprite>()
                                      .OrderBy(s => s.rect.y)
                                      .ToArray();

        // Objetos ordenados de ABAJO a ARRIBA según su altura en la escena
        Transform padre = transform.parent != null ? transform.parent : transform;
        SpriteRenderer[] renderers = padre.GetComponentsInChildren<SpriteRenderer>(true)
                                          .OrderBy(r => r.transform.position.y)
                                          .ToArray();

        for (int k = 0; k < renderers.Length; k++)
        {
            CarreteraSprites c = renderers[k].GetComponent<CarreteraSprites>();
            if (c == null) c = Undo.AddComponent<CarreteraSprites>(renderers[k].gameObject);

            Undo.RecordObject(c, "Configurar carretera");
            c.frames = orden;
            c.fps = fps;
            c.invertir = invertir;
            c.desfase = k;     // el objeto más bajo empieza con la tira más baja
            EditorUtility.SetDirty(c);
        }
        Debug.Log("Configurados " + renderers.Length + " objetos con " + orden.Length + " frames.");
#endif
    }
}