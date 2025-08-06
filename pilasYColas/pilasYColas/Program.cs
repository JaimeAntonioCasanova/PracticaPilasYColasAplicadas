using estructurasPilasyColas;
using System;
using System.Collections.Generic;

// Clase para representar un cliente
public class Cliente
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string TipoTransaccion { get; set; }
    public DateTime HoraLlegada { get; set; }

    public Cliente(int id, string nombre, string tipoTransaccion)
    {
        Id = id;
        Nombre = nombre;
        TipoTransaccion = tipoTransaccion;
        HoraLlegada = DateTime.Now;
    }

    public override string ToString()
    {
        return $"Cliente {Id}: {Nombre} - {TipoTransaccion} (Llegada: {HoraLlegada:HH:mm:ss})";
    }
}

// Clase principal del sistema bancario
public class SistemaBancario
{
    private Queue<Cliente> colaAtencion;
    private int contadorClientes;

    public SistemaBancario()
    {
        colaAtencion = new Queue<Cliente>();
        contadorClientes = 0;
    }

    // Método para agregar un cliente a la cola (Enqueue)
    public void LlegarCliente(string nombre, string tipoTransaccion)
    {
        contadorClientes++;
        Cliente nuevoCliente = new Cliente(contadorClientes, nombre, tipoTransaccion);

        colaAtencion.Enqueue(nuevoCliente); // Operación básica: Enqueue

        Console.WriteLine($" {nuevoCliente.Nombre} se ha unido a la cola.");
        Console.WriteLine($" Clientes en espera: {colaAtencion.Count}");
        Console.WriteLine();
    }

    // Método para atender al siguiente cliente (Dequeue)
    public void AtenderSiguienteCliente()
    {
        if (colaAtencion.Count == 0)
        {
            Console.WriteLine("❌ No hay clientes en la cola para atender.");
            Console.WriteLine();
            return;
        }

        Cliente clienteAtendido = colaAtencion.Dequeue(); // Operación básica: Dequeue

        Console.WriteLine($" Atendiendo a: {clienteAtendido}");

        // Simular tiempo de atención
        TimeSpan tiempoEspera = DateTime.Now - clienteAtendido.HoraLlegada;
        Console.WriteLine($" Tiempo de espera: {tiempoEspera.TotalSeconds:F1} segundos");
        Console.WriteLine($" Clientes restantes en cola: {colaAtencion.Count}");
        Console.WriteLine();
    }

    // Método para ver quién es el siguiente sin removerlo (Peek equivalente)
    public void VerSiguienteCliente()
    {
        if (colaAtencion.Count == 0)
        {
            Console.WriteLine("❌ No hay clientes en la cola.");
            Console.WriteLine();
            return;
        }

        Cliente siguienteCliente = colaAtencion.Peek(); // Operación para ver sin remover
        Console.WriteLine($" Siguiente cliente: {siguienteCliente}");
        Console.WriteLine();
    }

    // Método para mostrar toda la cola
    public void MostrarColaCompleta()
    {
        Console.WriteLine(" Estado actual de la cola:");
        Console.WriteLine("═══════════════════════════════");

        if (colaAtencion.Count == 0)
        {
            Console.WriteLine(" La cola está vacía.");
        }
        else
        {
            int posicion = 1;
            foreach (Cliente cliente in colaAtencion)
            {
                Console.WriteLine($"{posicion}. {cliente}");
                posicion++;
            }
        }

        Console.WriteLine($" Total de clientes en cola: {colaAtencion.Count}");
        Console.WriteLine();
    }

    // Método para obtener el número de clientes en cola
    public int ObtenerNumeroClientesEnCola()
    {
        return colaAtencion.Count;
    }

    // Método para verificar si la cola está vacía
    public bool ColaVacia()
    {
        return colaAtencion.Count == 0;
    }
}

// Programa principal con selector de aplicación
public class Program
{
    public static void Main()
    {
        Console.WriteLine(" SELECTOR DE APLICACIONES - PILAS Y COLAS ");
        Console.WriteLine("==============================================");
        Console.WriteLine();

        while (true)
        {
            MostrarMenuPrincipal();
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Console.Clear();
                    EjecutarSistemaBancario();
                    break;
                case "2":
                    Console.Clear();
                    EjecutarNavegadorWeb();
                    break;
                case "0":
                    Console.WriteLine(" ¡Gracias por usar las aplicaciones!");
                    return;
                default:
                    Console.WriteLine(" Opción no válida. Por favor, selecciona 1, 2 o 0.");
                    break;
            }

            Console.WriteLine("\n Regresando al menú principal...");
            Console.WriteLine("Presiona cualquier tecla para continuar...");
            Console.ReadKey();
            Console.Clear();
        }
    }

    private static void MostrarMenuPrincipal()
    {
        Console.WriteLine("═════════════ MENÚ PRINCIPAL ═════════════");
        Console.WriteLine("1.  Sistema Bancario (COLAS - FIFO)");
        Console.WriteLine("    Gestión de clientes con cola de atención");
        Console.WriteLine();
        Console.WriteLine("2.  Navegador Web (PILAS - LIFO)");
        Console.WriteLine("    Historial de navegación web");
        Console.WriteLine();
        Console.WriteLine("0.  Salir del programa");
        Console.WriteLine("═══════════════════════════════════════════");
        Console.Write("Selecciona una aplicación: ");
    }

    private static void EjecutarSistemaBancario()
    {
        Console.WriteLine(" SISTEMA DE ATENCIÓN BANCARIA ");
        Console.WriteLine("==================================");
        Console.WriteLine();

        SistemaBancario banco = new SistemaBancario();
        bool continuar = true;

        while (continuar)
        {
            MostrarMenuBanco();
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    AgregarCliente(banco);
                    break;
                case "2":
                    banco.AtenderSiguienteCliente();
                    break;
                case "3":
                    banco.VerSiguienteCliente();
                    break;
                case "4":
                    banco.MostrarColaCompleta();
                    break;
                case "5":
                    AtenderTodosLosClientes(banco);
                    break;
                case "6":
                    MostrarEstadisticas(banco);
                    break;
                case "0":
                    continuar = false;
                    break;
                default:
                    Console.WriteLine(" Opción no válida. Por favor, selecciona una opción del menú.");
                    break;
            }

            if (continuar)
            {
                Console.WriteLine("\nPresiona cualquier tecla para continuar...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }

    private static void EjecutarNavegadorWeb()
    {
        NavegadorWeb navegador = new NavegadorWeb();

        Console.WriteLine("\n¿Cómo deseas usar el navegador?");
        Console.WriteLine("1.  Modo interactivo (tú controlas)");
        Console.WriteLine("2.  Demostración automática");
        Console.Write("Selecciona una opción (1-2): ");

        string modo = Console.ReadLine();
        Console.Clear();

        if (modo == "2")
        {
            navegador.DemostracionAutomatica();
            Console.WriteLine("\n¿Deseas continuar en modo interactivo? (s/n): ");
            string continuar = Console.ReadLine()?.ToLower();

            if (continuar == "s" || continuar == "si" || continuar == "sí")
            {
                navegador.EjecutarSimulador();
            }
        }
        else
        {
            navegador.EjecutarSimulador();
        }
    }

    private static void MostrarMenuBanco()
    {
        Console.WriteLine("═══════════════ MENÚ BANCARIO ═══════════════");
        Console.WriteLine("1.  Agregar cliente a la cola (ENQUEUE)");
        Console.WriteLine("2.  Atender siguiente cliente (DEQUEUE)");
        Console.WriteLine("3.  Ver siguiente cliente (PEEK)");
        Console.WriteLine("4.  Mostrar cola completa");
        Console.WriteLine("5.  Atender todos los clientes");
        Console.WriteLine("6.  Ver estadísticas");
        Console.WriteLine("0.   Volver al menú principal");
        Console.WriteLine("═══════════════════════════════════════════════");
        Console.Write("Selecciona una opción: ");
    }

    private static void AgregarCliente(SistemaBancario banco)
    {
        Console.WriteLine("\n AGREGAR NUEVO CLIENTE:");
        Console.WriteLine("------------------------");

        Console.Write("Ingresa el nombre del cliente: ");
        string nombre = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(nombre))
        {
            Console.WriteLine(" El nombre no puede estar vacío.");
            return;
        }

        Console.WriteLine("\nSelecciona el tipo de transacción:");
        Console.WriteLine("1. Depósito");
        Console.WriteLine("2. Retiro");
        Console.WriteLine("3. Transferencia");
        Console.WriteLine("4. Consulta de saldo");
        Console.WriteLine("5. Apertura de cuenta");
        Console.WriteLine("6. Préstamo");
        Console.WriteLine("7. Otro");

        Console.Write("Opción: ");
        string tipoOpcion = Console.ReadLine();

        string tipoTransaccion = tipoOpcion switch
        {
            "1" => "Depósito",
            "2" => "Retiro",
            "3" => "Transferencia",
            "4" => "Consulta de saldo",
            "5" => "Apertura de cuenta",
            "6" => "Préstamo",
            "7" => ObtenerTipoPersonalizado(),
            _ => "Consulta general"
        };

        banco.LlegarCliente(nombre, tipoTransaccion);
    }

    private static string ObtenerTipoPersonalizado()
    {
        Console.Write("Describe el tipo de transacción: ");
        string tipoPersonalizado = Console.ReadLine();
        return string.IsNullOrWhiteSpace(tipoPersonalizado) ? "Consulta general" : tipoPersonalizado;
    }

    private static void AtenderTodosLosClientes(SistemaBancario banco)
    {
        Console.WriteLine("\n ATENDIENDO TODOS LOS CLIENTES:");
        Console.WriteLine("--------------------------------");

        if (banco.ColaVacia())
        {
            Console.WriteLine(" No hay clientes para atender.");
            return;
        }

        Console.Write("¿Estás seguro de que deseas atender a todos los clientes? (s/n): ");
        string confirmacion = Console.ReadLine().ToLower();

        if (confirmacion == "s" || confirmacion == "si" || confirmacion == "sí")
        {
            int clientesAtendidos = 0;
            while (!banco.ColaVacia())
            {
                banco.AtenderSiguienteCliente();
                clientesAtendidos++;
                System.Threading.Thread.Sleep(500); // Pequeña pausa para simular atención
            }
            Console.WriteLine($" Se atendieron {clientesAtendidos} clientes en total.");
        }
        else
        {
            Console.WriteLine(" Operación cancelada.");
        }
    }

    private static void MostrarEstadisticas(SistemaBancario banco)
    {
        Console.WriteLine("\n ESTADÍSTICAS DEL SISTEMA:");
        Console.WriteLine("-----------------------------");
        Console.WriteLine($" Clientes en cola: {banco.ObtenerNumeroClientesEnCola()}");
        Console.WriteLine($" Estado de la cola: {(banco.ColaVacia() ? "Vacía" : "Con clientes esperando")}");
        Console.WriteLine($" Hora actual: {DateTime.Now:HH:mm:ss}");
    }
}
