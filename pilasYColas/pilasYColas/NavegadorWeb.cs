using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace estructurasPilasyColas
{
    public class NavegadorWeb
    {
        private Stack<string> historialNavegacion;
        private string paginaActual;
        private int totalPaginasVisitadas;

        public NavegadorWeb()
        {
            historialNavegacion = new Stack<string>();
            paginaActual = null;
            totalPaginasVisitadas = 0;

            Console.WriteLine(" Navegador Web Iniciado");
            Console.WriteLine("=======================");
            Console.WriteLine("¡Bienvenido al simulador de navegador web!");
        }

        
        /// Visita una nueva página web y la añade al historial
        
        /// <param name="url">URL de la página a visitar</param>
        public void VisitarPagina(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                Console.WriteLine("  Error: URL inválida o vacía");
                return;
            }

            // Si hay una página actual, la guardamos en el historial antes de cambiar
            if (paginaActual != null)
            {
                historialNavegacion.Push(paginaActual);
            }

            // Establecer la nueva página como actual
            paginaActual = url;
            totalPaginasVisitadas++;

            Console.WriteLine($"\n Navegando a: {paginaActual}");
            Console.WriteLine($" Páginas en historial: {historialNavegacion.Count}");
            Console.WriteLine($" Total de páginas visitadas: {totalPaginasVisitadas}");
        }

        
        /// Regresa a la página anterior usando la pila del historial
        
        public void RegresarPaginaAnterior()
        {
            if (historialNavegacion.Count == 0)
            {
                Console.WriteLine("\n No hay páginas anteriores en el historial");
                Console.WriteLine("   Estás en la primera página visitada o no has navegado aún");
                return;
            }

            // Sacar la página anterior de la pila
            string paginaAnterior = historialNavegacion.Pop();

            Console.WriteLine($"\n⬅️  Regresando de: {paginaActual ?? "Página desconocida"}");
            Console.WriteLine($" Volviendo a: {paginaAnterior}");

            // La página actual ahora es la anterior
            paginaActual = paginaAnterior;

            Console.WriteLine($"📊 Páginas restantes en historial: {historialNavegacion.Count}");
        }

        
        /// Muestra el historial completo de navegación
        
        public void MostrarHistorial()
        {
            Console.WriteLine("\n HISTORIAL DE NAVEGACIÓN");
            Console.WriteLine("==========================");

            if (paginaActual == null && historialNavegacion.Count == 0)
            {
                Console.WriteLine(" No hay páginas en el historial");
                Console.WriteLine("   Comienza navegando a una página web");
                return;
            }

            // Mostrar página actual
            if (paginaActual != null)
            {
                Console.WriteLine($" ACTUAL: {paginaActual}");
            }

            // Mostrar historial (páginas anteriores)
            if (historialNavegacion.Count > 0)
            {
                Console.WriteLine("\n Páginas anteriores (más reciente primero):");

                // Convertir la pila a array para mostrar sin modificar la estructura
                string[] historialArray = historialNavegacion.ToArray();

                for (int i = 0; i < historialArray.Length; i++)
                {
                    Console.WriteLine($"   {i + 1}. {historialArray[i]}");
                }
            }
            else
            {
                Console.WriteLine("\n No hay páginas anteriores");
            }

            Console.WriteLine($"\n Estadísticas:");
            Console.WriteLine($"   • Página actual: {(paginaActual ?? "Ninguna")}");
            Console.WriteLine($"   • Páginas en historial: {historialNavegacion.Count}");
            Console.WriteLine($"   • Total visitadas: {totalPaginasVisitadas}");
        }

        
        /// Obtiene información sobre el estado actual del navegador
        
        /// <returns>Información del estado actual</returns>
        public string ObtenerEstadoActual()
        {
            if (paginaActual == null)
            {
                return "No hay ninguna página cargada";
            }

            return $"Página actual: {paginaActual} | Historial: {historialNavegacion.Count} páginas";
        }

        
        /// Verifica si es posible regresar a una página anterior
        
        /// <returns>True si hay páginas en el historial, false en caso contrario</returns>
        public bool PuedeRegresar()
        {
            return historialNavegacion.Count > 0;
        }

        
        /// Limpia todo el historial de navegación
        
        public void LimpiarHistorial()
        {
            int paginasEliminadas = historialNavegacion.Count;
            historialNavegacion.Clear();

            Console.WriteLine($"\n Historial limpiado");
            Console.WriteLine($"   Se eliminaron {paginasEliminadas} páginas del historial");
            Console.WriteLine($"   Página actual se mantiene: {paginaActual ?? "Ninguna"}");
        }

        
        /// Simula el cierre del navegador
        
        public void CerrarNavegador()
        {
            Console.WriteLine($"\n Cerrando navegador...");
            Console.WriteLine($"   Páginas visitadas en esta sesión: {totalPaginasVisitadas}");
            Console.WriteLine($"   Páginas en historial al cerrar: {historialNavegacion.Count}");

            historialNavegacion.Clear();
            paginaActual = null;
            totalPaginasVisitadas = 0;

            Console.WriteLine(" Navegador cerrado correctamente");
        }

        
        /// Ejecuta el simulador interactivo del navegador
        
        public void EjecutarSimulador()
        {
            Console.WriteLine("\n SIMULADOR INTERACTIVO DE NAVEGADOR WEB");
            Console.WriteLine("==========================================");
            MostrarAyuda();

            while (true)
            {
                Console.WriteLine($"\n{ObtenerEstadoActual()}");
                Console.Write("Ingrese comando (ayuda para ver opciones): ");
                string entrada = Console.ReadLine()?.Trim().ToLower();

                if (string.IsNullOrEmpty(entrada))
                    continue;

                string[] partes = entrada.Split(' ', 2);
                string comando = partes[0];

                switch (comando)
                {
                    case "ir":
                    case "visitar":
                        if (partes.Length > 1)
                        {
                            VisitarPagina(partes[1]);
                        }
                        else
                        {
                            Console.Write("Ingrese la URL a visitar: ");
                            string url = Console.ReadLine();
                            if (!string.IsNullOrWhiteSpace(url))
                            {
                                VisitarPagina(url);
                            }
                        }
                        break;

                    case "atras":
                    case "regresar":
                    case "back":
                        RegresarPaginaAnterior();
                        break;

                    case "historial":
                    case "historia":
                    case "ver":
                        MostrarHistorial();
                        break;

                    case "limpiar":
                    case "borrar":
                        LimpiarHistorial();
                        break;

                    case "estado":
                    case "info":
                        Console.WriteLine($"\n {ObtenerEstadoActual()}");
                        Console.WriteLine($"¿Puede regresar? {(PuedeRegresar() ? "Sí" : "No")}");
                        break;

                    case "ayuda":
                    case "help":
                        MostrarAyuda();
                        break;

                    case "salir":
                    case "exit":
                    case "cerrar":
                        CerrarNavegador();
                        return;

                    default:
                        Console.WriteLine(" Comando no reconocido. Escriba 'ayuda' para ver las opciones disponibles");
                        break;
                }
            }
        }

        
        /// Muestra la ayuda con todos los comandos disponibles
        
        private void MostrarAyuda()
        {
            Console.WriteLine("\n COMANDOS DISPONIBLES:");
            Console.WriteLine("========================");
            Console.WriteLine(" ir [URL]        - Visita una nueva página web");
            Console.WriteLine("  atras           - Regresa a la página anterior");
            Console.WriteLine(" historial       - Muestra todo el historial de navegación");
            Console.WriteLine(" limpiar         - Limpia el historial (mantiene página actual)");
            Console.WriteLine(" estado          - Muestra información del estado actual");
            Console.WriteLine(" ayuda           - Muestra esta ayuda");
            Console.WriteLine(" salir           - Cierra el navegador y termina");
            Console.WriteLine("\nEjemplos:");
            Console.WriteLine("  ir www.google.com");
            Console.WriteLine("  ir youtube.com");
            Console.WriteLine("  atras");
            Console.WriteLine("  historial");
        }

        
        /// Método para demostrar el funcionamiento con páginas de ejemplo
        
        public void DemostracionAutomatica()
        {
            Console.WriteLine("\n DEMOSTRACIÓN AUTOMÁTICA");
            Console.WriteLine("==========================");

            // Simular navegación
            VisitarPagina("www.google.com");
            System.Threading.Thread.Sleep(1000);

            VisitarPagina("www.youtube.com");
            System.Threading.Thread.Sleep(1000);

            VisitarPagina("www.github.com");
            System.Threading.Thread.Sleep(1000);

            VisitarPagina("stackoverflow.com");
            MostrarHistorial();

            System.Threading.Thread.Sleep(2000);

            // Demostrar regreso
            Console.WriteLine("\n--- Demostrando navegación hacia atrás ---");
            RegresarPaginaAnterior();
            System.Threading.Thread.Sleep(1000);

            RegresarPaginaAnterior();
            MostrarHistorial();

            Console.WriteLine("\n Demostración completada");
        }
    }
}