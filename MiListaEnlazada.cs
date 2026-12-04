using System;
using System.Diagnostics;
using System.Text;

namespace EDD_ListaEnlazada
{
    public class MiListaEnlazada
    {
        private Nodo _inicio;
        private Nodo _fin;
        private int _cantidad;

        public MiListaEnlazada()
        {
            _inicio = null;
            _fin = null;
            _cantidad = 0;
        }

        public bool EstaVacia
        {
            get { return _inicio == null; }
        }

        public int Cantidad
        {
            get { return _cantidad; }
        }

        // Utilidad para formatear el tiempo de ejecución en min, seg, ms y ns
        public static string FormatearTiempo(Stopwatch sw)
        {
            TimeSpan ts = sw.Elapsed;
            long nanosegundosTotales = (long)(sw.Elapsed.TotalMilliseconds * 1_000_000);
            long nanosegundosRestantes = nanosegundosTotales % 1_000_000;

            return $"{ts.Minutes} min, {ts.Seconds} seg, {ts.Milliseconds} ms, {nanosegundosRestantes} ns";
        }

        // 1. Agregar() - Inserta un elemento al final de la lista
        public bool Agregar(int valor)
        {
            Nodo nuevo = new Nodo(valor);

            if (EstaVacia)
            {
                _inicio = nuevo;
                _fin = nuevo;
            }
            else
            {
                _fin.Siguiente = nuevo;
                _fin = nuevo;
            }

            _cantidad++;
            return true;
        }

        // 2. Insertar() - Inserta un elemento en una posición específica
        public bool Insertar(int posicion, int valor)
        {
            if (posicion < 0 || posicion > _cantidad)
            {
                return false;
            }

            if (posicion == _cantidad)
            {
                return Agregar(valor);
            }

            Nodo nuevo = new Nodo(valor);

            if (posicion == 0)
            {
                nuevo.Siguiente = _inicio;
                _inicio = nuevo;
            }
            else
            {
                Nodo actual = _inicio;
                for (int i = 0; i < posicion - 1; i++)
                {
                    actual = actual.Siguiente;
                }
                nuevo.Siguiente = actual.Siguiente;
                actual.Siguiente = nuevo;
            }

            _cantidad++;
            return true;
        }

        // 3a. Eliminar() por posición
        public bool Eliminar(int posicion)
        {
            if (EstaVacia || posicion < 0 || posicion >= _cantidad)
            {
                return false;
            }

            if (posicion == 0)
            {
                _inicio = _inicio.Siguiente;
                if (_inicio == null)
                {
                    _fin = null;
                }
            }
            else
            {
                Nodo actual = _inicio;
                for (int i = 0; i < posicion - 1; i++)
                {
                    actual = actual.Siguiente;
                }
                actual.Siguiente = actual.Siguiente.Siguiente;
                if (actual.Siguiente == null)
                {
                    _fin = actual;
                }
            }

            _cantidad--;
            return true;
        }

        // 3b. EliminarPorValor() - Elimina la primera aparición del valor indicado
        public bool EliminarPorValor(int valor)
        {
            if (EstaVacia)
            {
                return false;
            }

            if (_inicio.Dato == valor)
            {
                _inicio = _inicio.Siguiente;
                if (_inicio == null)
                {
                    _fin = null;
                }
                _cantidad--;
                return true;
            }

            Nodo actual = _inicio;
            while (actual.Siguiente != null && actual.Siguiente.Dato != valor)
            {
                actual = actual.Siguiente;
            }

            if (actual.Siguiente != null)
            {
                actual.Siguiente = actual.Siguiente.Siguiente;
                if (actual.Siguiente == null)
                {
                    _fin = actual;
                }
                _cantidad--;
                return true;
            }

            return false;
        }

        // 4. Cambiar() - Modifica el valor almacenado en una posición determinada
        public bool Cambiar(int posicion, int nuevoValor)
        {
            if (EstaVacia || posicion < 0 || posicion >= _cantidad)
            {
                return false;
            }

            Nodo actual = _inicio;
            for (int i = 0; i < posicion; i++)
            {
                actual = actual.Siguiente;
            }

            actual.Dato = nuevoValor;
            return true;
        }

        // 5. Llenar() - Genera automáticamente valores aleatorios
        public void Llenar(int cantidadElementos, int minimo = 1, int maximo = 1000000)
        {
            Random random = new Random();
            for (int i = 0; i < cantidadElementos; i++)
            {
                Agregar(random.Next(minimo, maximo + 1));
            }
        }

        public void Limpiar()
        {
            _inicio = null;
            _fin = null;
            _cantidad = 0;
        }

        // 6. ToString() - Muestra el contenido completo de la lista (optimizado para grandes volúmenes)
        public override string ToString()
        {
            if (EstaVacia)
            {
                return "La lista está vacía.";
            }

            StringBuilder resultado = new StringBuilder();
            Nodo actual = _inicio;
            int limiteMostrar = 100;
            int i = 0;

            while (actual != null && i < limiteMostrar)
            {
                resultado.Append(actual.Dato);
                if (actual.Siguiente != null && i < limiteMostrar - 1)
                {
                    resultado.Append(" -> ");
                }
                actual = actual.Siguiente;
                i++;
            }

            if (_cantidad > limiteMostrar)
            {
                resultado.Append($" ... [+{_cantidad - limiteMostrar} elementos más. Total: {_cantidad}]");
            }

            return resultado.ToString();
        }

        // ==========================================
        // MÉTODOS DE ANÁLISIS NUMÉRICO
        // ==========================================

        // Determina si un número entero es par
        public bool EsPar(int numero)
        {
            return numero % 2 == 0;
        }

        // Determina si un número entero es primo (optimizado hasta raíz cuadrada)
        public bool EsPrimo(int numero)
        {
            if (numero <= 1) return false;
            if (numero == 2) return true;
            if (numero % 2 == 0) return false;

            int limite = (int)Math.Sqrt(numero);
            for (int i = 3; i <= limite; i += 2)
            {
                if (numero % i == 0)
                {
                    return false;
                }
            }

            return true;
        }

        // Devuelve una nueva MiListaEnlazada con todos los números pares encontrados
        public MiListaEnlazada ObtenerPares()
        {
            MiListaEnlazada listaPares = new MiListaEnlazada();
            Nodo actual = _inicio;

            while (actual != null)
            {
                if (EsPar(actual.Dato))
                {
                    listaPares.Agregar(actual.Dato);
                }
                actual = actual.Siguiente;
            }

            return listaPares;
        }

        // Devuelve una nueva MiListaEnlazada con todos los números primos encontrados
        public MiListaEnlazada ObtenerPrimos()
        {
            MiListaEnlazada listaPrimos = new MiListaEnlazada();
            Nodo actual = _inicio;

            while (actual != null)
            {
                if (EsPrimo(actual.Dato))
                {
                    listaPrimos.Agregar(actual.Dato);
                }
                actual = actual.Siguiente;
            }

            return listaPrimos;
        }

        // ==========================================
        // ALGORITMOS DE BÚSQUEDA
        // ==========================================

        // 1. Búsqueda Secuencial Simple - Devuelve el índice de la primera aparición o -1 si no existe
        public int BusquedaSecuencial(int valor)
        {
            Nodo actual = _inicio;
            int indice = 0;

            while (actual != null)
            {
                if (actual.Dato == valor)
                {
                    return indice;
                }
                actual = actual.Siguiente;
                indice++;
            }

            return -1;
        }

        // 2. Búsqueda Secuencial Mejorada (para listas ordenadas ascendentemente)
        // Se detiene anticipadamente si encuentra un valor mayor al buscado
        public int BusquedaMejorada(int valor)
        {
            Nodo actual = _inicio;
            int indice = 0;

            while (actual != null)
            {
                if (actual.Dato == valor)
                {
                    return indice;
                }

                // Como se asume ordenada ascendentemente, si el dato actual supera al buscado, ya no aparecerá
                if (actual.Dato > valor)
                {
                    return -1;
                }

                actual = actual.Siguiente;
                indice++;
            }

            return -1;
        }

        // 3. Buscar Todos - Devuelve una nueva MiListaEnlazada con todas las posiciones donde aparece el valor
        public MiListaEnlazada BuscarTodos(int valor)
        {
            MiListaEnlazada posiciones = new MiListaEnlazada();
            Nodo actual = _inicio;
            int indice = 0;

            while (actual != null)
            {
                if (actual.Dato == valor)
                {
                    posiciones.Agregar(indice);
                }
                actual = actual.Siguiente;
                indice++;
            }

            return posiciones;
        }
        // ==========================================
        // CLONACIÓN Y ALGORITMOS DE ORDENAMIENTO
        // ==========================================

        // Crea una copia exacta e independiente de la lista actual (O(n))
        public MiListaEnlazada Clonar()
        {
            MiListaEnlazada copia = new MiListaEnlazada();
            Nodo actual = _inicio;

            while (actual != null)
            {
                copia.Agregar(actual.Dato);
                actual = actual.Siguiente;
            }

            return copia;
        }

        // 1. Ordenamiento Burbuja (Bubble Sort) - Intercambio de datos adyacentes
        public void OrdenarBurbuja()
        {
            if (_inicio == null || _inicio.Siguiente == null) return;

            bool huboIntercambio;
            Nodo limite = null;

            do
            {
                huboIntercambio = false;
                Nodo actual = _inicio;

                while (actual.Siguiente != limite)
                {
                    if (actual.Dato > actual.Siguiente.Dato)
                    {
                        int temp = actual.Dato;
                        actual.Dato = actual.Siguiente.Dato;
                        actual.Siguiente.Dato = temp;
                        huboIntercambio = true;
                    }
                    actual = actual.Siguiente;
                }
                limite = actual;
            } while (huboIntercambio);
        }

        // 2. Ordenamiento por Selección (Selection Sort)
        public void OrdenarSeleccion()
        {
            if (_inicio == null || _inicio.Siguiente == null) return;

            Nodo actual = _inicio;

            while (actual != null)
            {
                Nodo minimo = actual;
                Nodo rastreador = actual.Siguiente;

                while (rastreador != null)
                {
                    if (rastreador.Dato < minimo.Dato)
                    {
                        minimo = rastreador;
                    }
                    rastreador = rastreador.Siguiente;
                }

                if (minimo != actual)
                {
                    int temp = actual.Dato;
                    actual.Dato = minimo.Dato;
                    minimo.Dato = temp;
                }

                actual = actual.Siguiente;
            }
        }

        // 3. Ordenamiento por Inserción (Insertion Sort) - Reconstrucción de enlaces
        public void OrdenarInsercion()
        {
            if (_inicio == null || _inicio.Siguiente == null) return;

            Nodo listaOrdenada = null;
            Nodo actual = _inicio;

            while (actual != null)
            {
                Nodo siguiente = actual.Siguiente;

                if (listaOrdenada == null || listaOrdenada.Dato >= actual.Dato)
                {
                    actual.Siguiente = listaOrdenada;
                    listaOrdenada = actual;
                }
                else
                {
                    Nodo temp = listaOrdenada;
                    while (temp.Siguiente != null && temp.Siguiente.Dato < actual.Dato)
                    {
                        temp = temp.Siguiente;
                    }
                    actual.Siguiente = temp.Siguiente;
                    temp.Siguiente = actual;
                }

                actual = siguiente;
            }

            // Actualizar referencias _inicio y _fin de la lista
            _inicio = listaOrdenada;
            Nodo punteroFin = _inicio;
            while (punteroFin != null && punteroFin.Siguiente != null)
            {
                punteroFin = punteroFin.Siguiente;
            }
            _fin = punteroFin;
        }

    }
}