using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class RankingUI : MonoBehaviour
{
    [Header("Sesión")]
    public TMP_Text textoSesion;
    public float segundosCerrarSesion = 5f;

    [Header("Registro")]
    public GameObject panelRegistro;
    public TMP_InputField inputNombre;
    public TMP_InputField inputContacto;
    public Toggle toggleConsentimiento;
    public TMP_Text textoError;

    [Header("Ranking")]
    public GameObject panelRanking;
    public TMP_Text[] filas;                // 10 textos

    private float mantenido;

    void Start()
    {
        panelRegistro.SetActive(false);
        panelRanking.SetActive(false);
        ActualizarSesion();
    }

    void Update()
    {
        // B mantenida N segundos = cerrar sesión (no cuenta si se está escribiendo en el registro)
        if (panelRegistro.activeSelf || Keyboard.current == null) { mantenido = 0f; return; }

        if (SesionActual.HayJugador && Keyboard.current.bKey.isPressed)
        {
            mantenido += Time.unscaledDeltaTime;
            if (mantenido >= segundosCerrarSesion)
            {
                SesionActual.Cerrar();
                ActualizarSesion();
                mantenido = 0f;
            }
        }
        else mantenido = 0f;
    }

    void ActualizarSesion()
    {
        textoSesion.text = SesionActual.Texto;
    }

    // ---- Botón "Registrar" ----
    public void AbrirRegistro()
    {
        inputNombre.text = "";
        inputContacto.text = "";
        toggleConsentimiento.isOn = false;
        textoError.text = "";
        panelRegistro.SetActive(true);
    }

    // ---- Botón "Confirmar" del panel de registro ----
    public void ConfirmarRegistro()
    {
        string nombre = inputNombre.text.Trim();
        string contacto = inputContacto.text.Trim();

        if (string.IsNullOrWhiteSpace(nombre)) { textoError.text = "Escribe un nombre."; return; }
        if (!ContactoValido(contacto)) { textoError.text = "Escribe un correo o un teléfono válido."; return; }
        if (!toggleConsentimiento.isOn) { textoError.text = "Debes aceptar el uso de tus datos."; return; }

        SesionActual.Iniciar(nombre, contacto);
        panelRegistro.SetActive(false);
        ActualizarSesion();
    }

    // ---- Botón "Cancelar" ----
    public void CerrarRegistro() { panelRegistro.SetActive(false); }

    // ---- Botón "Ranking" ----
    public void AbrirRanking()
    {
        var top = RankingManager.Top(filas.Length);
        for (int i = 0; i < filas.Length; i++)
        {
            filas[i].text = i < top.Count
                ? $"{i + 1}. {top[i].nombre}  -  {top[i].tiempo:F2} s"
                : $"{i + 1}. ---";
        }
        panelRanking.SetActive(true);
    }

    public void CerrarRanking() { panelRanking.SetActive(false); }

    static bool ContactoValido(string c)
    {
        if (c.Contains("@") && c.Contains(".")) return true;   // correo
        return c.Count(char.IsDigit) >= 9;                     // teléfono
    }
}