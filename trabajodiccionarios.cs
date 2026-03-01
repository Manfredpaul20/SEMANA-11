using System;
using System.Collections.Generic;

class Traductor
{
    static void Main()
    {
        Dictionary<string, string> diccionario = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            {"time", "tiempo"},
            {"person", "persona"},
            {"year", "año"},
            {"way", "camino"},
            {"day", "día"},
            {"thing", "cosa"},
            {"man", "hombre"},
            {"world", "mundo"},
            {"life", "vida"},
            {"hand", "mano"},
            {"eye", "ojo"}
        };

        int opcion;

        do
        {
            Console.WriteLine("\n==================== MENÚ ====================");
            Console.WriteLine("1. Traducir una frase");
            Console.WriteLine("2. Agregar palabras al diccionario");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    TraducirFrase(diccionario);
                    break;

                case 2:
                    AgregarPalabra(diccionario);
                    break;

                case 0:
                    Console.WriteLine("Saliendo...");
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }

        } while (opcion != 0);
    }

    static void TraducirFrase(Dictionary<string, string> dic)
    {
        Console.Write("\nIngrese una frase: ");
        string frase = Console.ReadLine();

        string[] palabras = frase.Split(' ');
        string resultado = "";

        foreach (string palabra in palabras)
        {
            string limpia = palabra.ToLower().Trim(',', '.', ';', ':');

            if (dic.ContainsKey(limpia))
                resultado += dic[limpia] + " ";
            else
                resultado += palabra + " ";
        }

        Console.WriteLine("Traducción: " + resultado);
    }

    static void AgregarPalabra(Dictionary<string, string> dic)
    {
        Console.Write("\nIngrese palabra en inglés: ");
        string ingles = Console.ReadLine().ToLower();

        Console.Write("Ingrese traducción en español: ");
        string espanol = Console.ReadLine().ToLower();

        if (!dic.ContainsKey(ingles))
        {
            dic.Add(ingles, espanol);
            Console.WriteLine("Palabra agregada correctamente.");
        }
        else
        {
            Console.WriteLine("La palabra ya existe en el diccionario.");
        }
    }
}

