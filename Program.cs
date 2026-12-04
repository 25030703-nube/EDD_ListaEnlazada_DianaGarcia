using System;
using System.Diagnostics;

namespace EDD_ListaEnlazada
{
    class Program
    {
        static void Main(string[] args)
        {
            MiListaEnlazada lista = new MiListaEnlazada();
            int opcion = 0;

            do
            {
                Console.WriteLine("\n=======================================================");
                Console.WriteLine("   GESTIÓN DE LISTA ENLAZADA SIMPLE (500,000+ DATOS)   ");
                Console.WriteLine("=======================================================");
                Console.WriteLine($"Elementos actuales en memoria: {lista.Cantidad:N0}");
                Console.WriteLine("-------------------------------------------------------");
                Console.WriteLine("1. Llenar lista con datos aleatorios");
                Console.WriteLine("2. Agregar elemento al final");
                Console.WriteLine("3. Insertar elemento en posición específica");
                Console.WriteLine("4. Modificar (Cambiar) elemento por posición");
                Console.WriteLine("5. Eliminar elemento por posición");
                Console.WriteLine("6. Mostrar lista (vista previa)");
                Console.WriteLine("7. Obtener números PARES");
                Console.WriteLine("8. Obtener números PRIMOS");
                Console.WriteLine("9. Búsqueda Secuencial (primera aparición)");
                Console.WriteLine("10. Búsqueda Mejorada (requiere lista ordenada)");
                Console.WriteLine("11. Buscar TODAS las apariciones de un valor");
                Console.WriteLine("12. Ordenar lista (Burbuja / Selección / Inserción)");
                Console.WriteLine("13. Ejecutar Benchmark Automático (500,000+ registros)");
                Console.WriteLine("14. Limpiar lista");
                Console.WriteLine("0. Salir");
                Console.Write("\nSeleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Entrada inválida. Ingrese un número.");
                    continue;
                }

                Stopwatch sw = new Stopwatch();

                switch (opcion)
                {
                    case 1:
                        Console.Write("Cantidad de elementos a generar (ej. 500000): ");
                        int cant = int.Parse(Console.ReadLine() ?? "100");
                        Console.Write("Valor mínimo: ");
                        int min = int.Parse(Console.ReadLine() ?? "1");
                        Console.Write("Valor máximo: ");
                        int max = int.Parse(Console.ReadLine() ?? "1000000");

                        sw.Restart();
                        lista.Llenar(cant, min, max);
                        sw.Stop();
                        Console.WriteLine($"[OK] Se agregaron {cant:N0} elementos en {MiListaEnlazada.FormatearTiempo(sw)}.");
                        break;

                    case 2:
                        Console.Write("Valor entero a agregar: ");
                        int valAgregar = int.Parse(Console.ReadLine() ?? "0");
                        sw.Restart();
                        lista.Agregar(valAgregar);
                        sw.Stop();
                        Console.WriteLine($"[OK] Agregado en {MiListaEnlazada.FormatearTiempo(sw)}.");
                        break;

                    case 3:
                        Console.Write("Índice donde insertar: ");
                        int idxIns = int.Parse(Console.ReadLine() ?? "0");
                        Console.Write("Valor entero a insertar: ");
                        int valIns = int.Parse(Console.ReadLine() ?? "0");
                        try
                        {
                            sw.Restart();
                            lista.Insertar(idxIns, valIns);
                            sw.Stop();
                            Console.WriteLine($"[OK] Insertado en {MiListaEnlazada.FormatearTiempo(sw)}.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"[Error] {ex.Message}");
                        }
                        break;

                    case 4:
                        Console.Write("Índice del elemento a modificar: ");
                        int idxMod = int.Parse(Console.ReadLine() ?? "0");
                        Console.Write("Nuevo valor entero: ");
                        int valMod = int.Parse(Console.ReadLine() ?? "0");
                        try
                        {
                            sw.Restart();
                            lista.Cambiar(idxMod, valMod);
                            sw.Stop();
                            Console.WriteLine($"[OK] Modificado en {MiListaEnlazada.FormatearTiempo(sw)}.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"[Error] {ex.Message}");
                        }
                        break;

                    case 5:
                        Console.Write("Índice del elemento a eliminar: ");
                        int idxElim = int.Parse(Console.ReadLine() ?? "0");
                        try
                        {
                            sw.Restart();
                            bool eliminado = lista.Eliminar(idxElim);
                            sw.Stop();
                            Console.WriteLine(eliminado
                                ? $"[OK] Elemento en índice {idxElim} eliminado en {MiListaEnlazada.FormatearTiempo(sw)}."
                                : "[Error] No se pudo eliminar el elemento.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"[Error] {ex.Message}");
                        }
                        break;

                    case 6:
                        Console.WriteLine("\nContenido de la lista:");
                        Console.WriteLine(lista.ToString());
                        break;

                    case 7:
                        sw.Restart();
                        MiListaEnlazada pares = lista.ObtenerPares();
                        sw.Stop();
                        Console.WriteLine($"[OK] Se encontraron {pares.Cantidad:N0} números pares en {MiListaEnlazada.FormatearTiempo(sw)}.");
                        Console.WriteLine("Muestra: " + pares.ToString());
                        break;

                    case 8:
                        sw.Restart();
                        MiListaEnlazada primos = lista.ObtenerPrimos();
                        sw.Stop();
                        Console.WriteLine($"[OK] Se encontraron {primos.Cantidad:N0} números primos en {MiListaEnlazada.FormatearTiempo(sw)}.");
                        Console.WriteLine("Muestra: " + primos.ToString());
                        break;

                    case 9:
                        Console.Write("Valor a buscar (Secuencial): ");
                        int bSec = int.Parse(Console.ReadLine() ?? "0");
                        sw.Restart();
                        int posSec = lista.BusquedaSecuencial(bSec);
                        sw.Stop();
                        Console.WriteLine(posSec != -1
                            ? $"[OK] Encontrado en índice {posSec:N0} en {MiListaEnlazada.FormatearTiempo(sw)}."
                            : $"[Info] No encontrado. Tiempo: {MiListaEnlazada.FormatearTiempo(sw)}.");
                        break;

                    case 10:
                        Console.Write("Valor a buscar (Mejorada - lista ordenada): ");
                        int bMej = int.Parse(Console.ReadLine() ?? "0");
                        sw.Restart();
                        int posMej = lista.BusquedaMejorada(bMej);
                        sw.Stop();
                        Console.WriteLine(posMej != -1
                            ? $"[OK] Encontrado en índice {posMej:N0} en {MiListaEnlazada.FormatearTiempo(sw)}."
                            : $"[Info] No encontrado (detención anticipada). Tiempo: {MiListaEnlazada.FormatearTiempo(sw)}.");
                        break;

                    case 11:
                        Console.Write("Valor a buscar (Todas las apariciones): ");
                        int bTodos = int.Parse(Console.ReadLine() ?? "0");
                        sw.Restart();
                        MiListaEnlazada apariciones = lista.BuscarTodos(bTodos);
                        sw.Stop();
                        Console.WriteLine($"[OK] Aparece {apariciones.Cantidad:N0} veces en {MiListaEnlazada.FormatearTiempo(sw)}.");
                        Console.WriteLine("Índices: " + apariciones.ToString());
                        break;

                    case 12:
                        Console.WriteLine("Seleccione algoritmo de ordenamiento:");
                        Console.WriteLine("  1. Burbuja (Bubble Sort)");
                        Console.WriteLine("  2. Selección (Selection Sort)");
                        Console.WriteLine("  3. Inserción (Insertion Sort)");
                        Console.Write("Opción: ");
                        int alg = int.Parse(Console.ReadLine() ?? "3");

                        Console.WriteLine("Ordenando lista... (Nota: para 500,000 datos, O(n^2) puede tomar varios minutos)");
                        sw.Restart();
                        if (alg == 1) lista.OrdenarBurbuja();
                        else if (alg == 2) lista.OrdenarSeleccion();
                        else lista.OrdenarInsercion();
                        sw.Stop();
                        Console.WriteLine($"[OK] Lista ordenada ({lista.Cantidad:N0} elementos) en {MiListaEnlazada.FormatearTiempo(sw)}.");
                        break;

                    case 13:
                        EjecutarBenchmark();
                        break;

                    case 14:
                        lista.Limpiar();
                        Console.WriteLine("[OK] Lista vaciada correctamente.");
                        break;

                    case 0:
                        Console.WriteLine("Saliendo del sistema...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            } while (opcion != 0);
        }

        static void EjecutarBenchmark()
        {
            Console.WriteLine("\n=======================================================");
            Console.WriteLine("   BENCHMARK DE RENDIMIENTO (500,000+ ELEMENTOS)       ");
            Console.WriteLine("=======================================================");

            int nGrande = 500000;
            MiListaEnlazada listaGrande = new MiListaEnlazada();
            Stopwatch sw = new Stopwatch();

            // 1. Inserción masiva (500,000 elementos)
            sw.Restart();
            listaGrande.Llenar(nGrande, 1, 1000000);
            sw.Stop();
            Console.WriteLine($"1. Llenado de {nGrande:N0} elementos: {MiListaEnlazada.FormatearTiempo(sw)}");

            // 2. Filtrado de Pares y Primos en 500,000 elementos
            sw.Restart();
            MiListaEnlazada pares = listaGrande.ObtenerPares();
            sw.Stop();
            Console.WriteLine($"2. ObtenerPares ({pares.Cantidad:N0} encontrados): {MiListaEnlazada.FormatearTiempo(sw)}");

            sw.Restart();
            MiListaEnlazada primos = listaGrande.ObtenerPrimos();
            sw.Stop();
            Console.WriteLine($"3. ObtenerPrimos ({primos.Cantidad:N0} encontrados): {MiListaEnlazada.FormatearTiempo(sw)}");

            // 3. Búsquedas en 500,000 elementos (peor caso: valor inexistente -1)
            sw.Restart();
            listaGrande.BusquedaSecuencial(-1);
            sw.Stop();
            Console.WriteLine($"4. BusquedaSecuencial (500,000 nodos, peor caso): {MiListaEnlazada.FormatearTiempo(sw)}");

            sw.Restart();
            listaGrande.BuscarTodos(500);
            sw.Stop();
            Console.WriteLine($"5. BuscarTodos (500,000 nodos): {MiListaEnlazada.FormatearTiempo(sw)}");

            // 4. Comparativa de Ordenamiento O(n^2)
            // Usamos una muestra controlada de 25,000 nodos clonados para comparar los 3 algoritmos en segundos,
            // ya que 500,000 nodos en O(n^2) realiza ~250,000,000,000 iteraciones.
            int nOrden = 25000;
            Console.WriteLine($"\n--- Comparativa de Ordenamiento O(n^2) sobre {nOrden:N0} nodos idénticos ---");
            MiListaEnlazada baseOrden = new MiListaEnlazada();
            baseOrden.Llenar(nOrden, 1, 100000);

            MiListaEnlazada cBurbuja = baseOrden.Clonar();
            sw.Restart();
            cBurbuja.OrdenarBurbuja();
            sw.Stop();
            Console.WriteLine($"6. OrdenarBurbuja ({nOrden:N0} nodos): {MiListaEnlazada.FormatearTiempo(sw)}");

            MiListaEnlazada cSeleccion = baseOrden.Clonar();
            sw.Restart();
            cSeleccion.OrdenarSeleccion();
            sw.Stop();
            Console.WriteLine($"7. OrdenarSeleccion ({nOrden:N0} nodos): {MiListaEnlazada.FormatearTiempo(sw)}");

            MiListaEnlazada cInsercion = baseOrden.Clonar();
            sw.Restart();
            cInsercion.OrdenarInsercion();
            sw.Stop();
            Console.WriteLine($"8. OrdenarInsercion ({nOrden:N0} nodos): {MiListaEnlazada.FormatearTiempo(sw)}");

            // 5. Búsqueda Mejorada sobre lista ya ordenada
            sw.Restart();
            cInsercion.BusquedaMejorada(0); // Valor menor al mínimo (detención inmediata O(1))
            sw.Stop();
            Console.WriteLine($"9. BusquedaMejorada (detención anticipada en lista ordenada): {MiListaEnlazada.FormatearTiempo(sw)}");
            Console.WriteLine("=======================================================\n");
        }
    }
}
