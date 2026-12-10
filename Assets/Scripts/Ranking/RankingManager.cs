using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

[Serializable]
public class EntradaRanking
{
    public string nombre;
    public string contacto;   // no se muestra en pantalla
    public float tiempo;      // segundos hasta ganar (menos = mejor)
}

[Serializable]
class DatosRanking
{
    public List<EntradaRanking> entradas = new List<EntradaRanking>();
}

public static class RankingManager
{
    static string Ruta => Path.Combine(Application.persistentDataPath, "ranking.json");
    static DatosRanking datos;

    static void Cargar()
    {
        if (datos != null) return;
        datos = File.Exists(Ruta)
            ? JsonUtility.FromJson<DatosRanking>(File.ReadAllText(Ruta))
            : new DatosRanking();
    }

    static string Clave(string contacto)
    {
        return contacto.Trim().ToLowerInvariant().Replace(" ", "");
    }

    // Devuelve true si el tiempo es nuevo récord personal (o primera partida)
    public static bool Anadir(string nombre, string contacto, float tiempo)
    {
        Cargar();
        string clave = Clave(contacto);

        EntradaRanking existente = datos.entradas.FirstOrDefault(e => Clave(e.contacto) == clave);

        if (existente != null)
        {
            if (tiempo >= existente.tiempo) return false;   // no mejora su marca
            existente.tiempo = tiempo;
            existente.nombre = nombre;                      // por si lo escribió distinto
        }
        else
        {
            datos.entradas.Add(new EntradaRanking { nombre = nombre, contacto = contacto, tiempo = tiempo });
        }

        datos.entradas = datos.entradas.OrderBy(e => e.tiempo).ToList();
        File.WriteAllText(Ruta, JsonUtility.ToJson(datos, true));
        return true;
    }

    public static List<EntradaRanking> Top(int n = 10)
    {
        Cargar();
        return datos.entradas.Take(n).ToList();
    }
}