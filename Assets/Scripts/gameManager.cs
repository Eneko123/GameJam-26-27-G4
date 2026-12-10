using UnityEngine;
using System;

public class gameManager : MonoBehaviour
{
    [Header("Sonidos")]
    public AudioSource audioSource;
    public AudioClip sonidoCrash;
    public SoundController soundController;
    public static gameManager instance;

    public event Action OnCrashed;
    public event Action OnVictoria;     // velocidad llegó a 0

    public float velocidad;
    public float velocidadInicial = 120f;
    public float velocidadMaxima = 200f;

    public bool gamePaused = false;
    public bool crshed = false;
    public bool ganado = false;

    public GameObject tutorialObject1;
    public GameObject tutorialObject2;

    public float velocidadCarretera = 20f;   // divisor: más alto = el mundo se mueve más lento

    // Unidades de mundo por segundo. Vale 0 si hay choque o victoria (velocidad = 0)
    public float VelocidadMundo => crshed ? 0f : velocidad / velocidadCarretera;

    private void Awake()
    {
        if (instance == null) instance = this;
    }

    void Start()
    {
        velocidad = velocidadInicial;
    }

    // delta negativo = frenar (minijuego ganado), positivo = acelerar (minijuego perdido)
    public void CambiarVelocidad(float delta)
    {
        if (crshed || ganado)
        { 
        return;
        }


        velocidad = Mathf.Clamp(velocidad + delta, 0f, velocidadMaxima);

        if (velocidad <= 0f)
            ganado = true;   // el aviso (OnVictoria) lo da ConfirmarVictoria cuando acaba el glitch
    }

    // Lo llama minijuegoManager cuando ya terminó el último minijuego y su glitch
    public void ConfirmarVictoria()
    {
        if (crshed || !ganado) return;
        OnVictoria?.Invoke();
    }

    public void Crash()
    {
        if (crshed) return;
        Debug.Log("funciona crash");
        crshed = true;
        soundController.AccidenteSound();
        OnCrashed?.Invoke();
        if (tutorialObject1.activeSelf) tutorialObject1.SetActive(false);
        if (tutorialObject2.activeSelf) tutorialObject2.SetActive(false);
    }

    private float ignorarEntradaHasta = 0f;

    // true mientras el juego esté pausado o recién reanudado
    public bool EntradaBloqueada => Time.timeScale == 0 || Time.unscaledTime < ignorarEntradaHasta;

    public void BloquearEntrada(float segundos = 0.25f)
    {
        ignorarEntradaHasta = Time.unscaledTime + segundos;
    }

    public float tiempoPartida;

    void Update()
    {
        if (!crshed && !ganado) tiempoPartida += Time.deltaTime;
    }
}