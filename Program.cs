using System;
using System.Diagnostics;

namespace EDD_ListaEnlazada
{
    class Program
    {
        static void Main(string[] args)
        {
            MiListaEnlazada lista = new MiListaEnlazada();

            // 1. Prueba de Agregar, Insertar, Cambiar y Eliminar
            lista.Agregar(10);
            lista.Agregar(25);
            lista.Agregar(7);
            lista.Agregar(14);
            lista.Insertar(1, 99);
            lista.Cambiar(0, 11);

            Console.WriteLine("Lista actual:");
            Console.WriteLine(lista.ToString());
            Console.WriteLine($"Cantidad de elementos: {lista.Cantidad}\n");

            // 2. Prueba de Análisis Numérico (Pares y Primos)
            MiListaEnlazada pares = lista.ObtenerPares();
            MiListaEnlazada primos = lista.ObtenerPrimos();

            Console.WriteLine("Números Pares encontrados: " + pares.ToString());
            Console.WriteLine("Números Primos encontrados: " + primos.ToString());
            Console.WriteLine($"¿El 7 es primo? {lista.EsPrimo(7)} | ¿El 14 es par? {lista.EsPar(14)}\n");

            // 3. Prueba de volumen y medición de tiempo (500,000 elementos)
            lista.Limpiar();
            Stopwatch sw = Stopwatch.StartNew();
            lista.Llenar(500000, 1, 1000000);
            sw.Stop();

            Console.WriteLine($"Lista llenada con {lista.Cantidad} elementos en: {MiListaEnlazada.FormatearTiempo(sw)}");
            Console.WriteLine("Primeros elementos: " + lista.ToString());
        }
    }
}
