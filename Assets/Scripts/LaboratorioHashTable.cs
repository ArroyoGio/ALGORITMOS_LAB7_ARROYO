using UnityEngine;
using System.Collections.Generic;

public class LaboratorioHashTable : MonoBehaviour
{
    void Start()
    {
        Ejercicio1();
        Ejercicio2();
        Ejercicio3();
        Ejercicio4();
        Ejercicio5();
        Ejercicio6();
    }

    void Ejercicio1()
    {
        Debug.Log("CLAVES ENTERAS CON NOMBRES");

        TablaHashPersonalizada<int, string> tabla = new TablaHashPersonalizada<int, string>();

        tabla.Agregar(1, "Jugador");
        tabla.Agregar(2, "Enemigo");
        tabla.Agregar(3, "Arma");

        tabla.MostrarDistribucion();
    }

    void Ejercicio2()
    {
        Debug.Log("CLAVES STRING CON OBJETOS");

        TablaHashPersonalizada<string, GameObject> tabla = new TablaHashPersonalizada<string, GameObject>();

        GameObject jugador = new GameObject("Jugador");
        tabla.Agregar("player_01", jugador);

        tabla.Obtener("player_01", out GameObject objEncontrado);
        Debug.Log("Encontrado: " + objEncontrado.name);
    }

    void Ejercicio3()
    {
        Debug.Log("FORZAR COLISIONES");

        TablaHashPersonalizada<int, string> tabla = new TablaHashPersonalizada<int, string>(3);

        tabla.Agregar(1, "A");
        tabla.Agregar(4, "B");
        tabla.Agregar(7, "C");

        tabla.MostrarDistribucion();
    }

    void Ejercicio4()
    {
        Debug.Log("TABLAS DE DISTINTOS TAMAÑOS");

        TablaHashPersonalizada<int, string> tablaChica = new TablaHashPersonalizada<int, string>(3);
        TablaHashPersonalizada<int, string> tablaGrande = new TablaHashPersonalizada<int, string>(10);

        for (int i = 0; i < 5; i++)
        {
            tablaChica.Agregar(i, $"valor{i}");
            tablaGrande.Agregar(i, $"valor{i}");
        }

        Debug.Log("Tabla Chica");
        tablaChica.MostrarDistribucion();

        Debug.Log("Tabla Grande");
        tablaGrande.MostrarDistribucion();
    }

    void Ejercicio5()
    {
        Debug.Log("ELIMINAR ELEMENTOS");

        TablaHashPersonalizada<string, int> tabla = new TablaHashPersonalizada<string, int>();

        tabla.Agregar("A", 100);
        tabla.Agregar("B", 200);

        tabla.Eliminar("A");

        if (!tabla.Obtener("A", out int valor))
        {
            Debug.Log("'A' fue eliminado correctamente");
        }
    }

    void Ejercicio6()
    {
        Debug.Log("COMPARAR CON DICTIONARY TT");

        TablaHashPersonalizada<string, string> miTabla = new TablaHashPersonalizada<string, string>();
        Dictionary<string, string> dictionary = new Dictionary<string, string>();

        miTabla.Agregar("hola", "hello");
        dictionary.Add("hola", "hello");

        miTabla.Obtener("hola", out string miValor);
        string dictValor = dictionary["hola"];

        Debug.Log($"Mi tabla: {miValor}");
        Debug.Log($"Dictionary: {dictValor}");
    }
}