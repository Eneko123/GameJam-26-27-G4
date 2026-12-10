public static class SesionActual
{
    public static string Nombre { get; private set; }
    public static string Contacto { get; private set; }

    public static bool HayJugador => !string.IsNullOrEmpty(Contacto);
    public static string Texto => HayJugador ? $"Sesión de: {Nombre}" : "Sesión de: Invitado";

    public static void Iniciar(string nombre, string contacto)
    {
        Nombre = nombre;
        Contacto = contacto;
    }

    public static void Cerrar()
    {
        Nombre = null;
        Contacto = null;
    }
}