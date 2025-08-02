using AvionExamen.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvionExamen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BaseDeDatos.CargarDatos();

            string opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("===== MENÚ AERONÁUTICO =====");
                Console.WriteLine("1. Crear Avión");
                Console.WriteLine("2. Ver todos los Aviones");
                Console.WriteLine("3. Consultar Avión por ID");
                Console.WriteLine("4. Modificar Avión");
                Console.WriteLine("5. Eliminar Avión");
                Console.WriteLine("6. Crear Aeropuerto");
                Console.WriteLine("7. Ver todos los Aeropuertos");
                Console.WriteLine("8. Consultar Aeropuerto por ID");
                Console.WriteLine("9. Modificar Aeropuerto");
                Console.WriteLine("10. Eliminar Aeropuerto");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        CrearAvion();
                        break;
                    case "2":
                        VerTodosAviones();
                        break;
                    case "3":
                        ConsultarAvionPorId();
                        break;
                    case "4":
                        ModificarAvion();
                        break;
                    case "5":
                        EliminarAvion();
                        break;
                    case "6":
                        CrearAeropuerto();
                        break;
                    case "7":
                        VerTodosAeropuertos();
                        break;
                    case "8":
                        ConsultarAeropuertoPorId();
                        break;
                    case "9":
                        ModificarAeropuerto();
                        break;
                    case "10":
                        EliminarAeropuerto();
                        break;
                    case "0":
                        Console.WriteLine("Guardando datos y saliendo...");
                        BaseDeDatos.GuardarDatos();
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
                if (opcion != "0")
                {
                    Console.WriteLine("Presione una tecla para continuar...");
                    Console.ReadKey();
                }
            } while (opcion != "0");
        }

        static void CrearAvion()
        {
            Console.Write("Modelo: ");
            string modelo = Console.ReadLine();
            Console.Write("Marca: ");
            string marca = Console.ReadLine();

            Console.Write("Capacidad: ");
            if (!int.TryParse(Console.ReadLine(), out int capacidad))
            {
                Console.WriteLine("Capacidad inválida.");
                return;
            }

            Console.Write("Velocidad máxima (km/h): ");
            if (!int.TryParse(Console.ReadLine(), out int velocidad))
            {
                Console.WriteLine("Velocidad inválida.");
                return;
            }

            var avion = new Avion(modelo, marca, capacidad, velocidad);
            BaseDeDatos.Aviones.Add(avion);
            Console.WriteLine("Avión creado correctamente.");
        }

        static void VerTodosAviones()
        {
            if (BaseDeDatos.Aviones.Count == 0)
            {
                Console.WriteLine("No hay aviones registrados.");
                return;
            }

            foreach (var a in BaseDeDatos.Aviones)
                a.Imprimir();
        }

        static void ConsultarAvionPorId()
        {
            Console.Write("ID del avión: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            var avion = BaseDeDatos.ConsultarAvionPorId(id);
            if (avion != null)
                avion.Imprimir();
            else
                Console.WriteLine("No se encontró el avión con ese ID.");
        }

        static void ModificarAvion()
        {
            Console.Write("ID del avión a modificar: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            var avion = BaseDeDatos.ConsultarAvionPorId(id);
            if (avion == null)
            {
                Console.WriteLine("No existe avión con ese ID.");
                return;
            }

            Console.Write("Nuevo modelo: ");
            string modelo = Console.ReadLine();

            Console.Write("Nueva marca: ");
            string marca = Console.ReadLine();

            Console.Write("Nueva capacidad: ");
            if (!int.TryParse(Console.ReadLine(), out int capacidad))
            {
                Console.WriteLine("Capacidad inválida.");
                return;
            }

            Console.Write("Nueva velocidad máxima (km/h): ");
            if (!int.TryParse(Console.ReadLine(), out int velocidad))
            {
                Console.WriteLine("Velocidad inválida.");
                return;
            }

            bool modificado = BaseDeDatos.ModificarAvion(id, modelo, marca, capacidad, velocidad);
            Console.WriteLine(modificado ? "Avión modificado correctamente." : "Error al modificar el avión.");
        }

        static void EliminarAvion()
        {
            Console.Write("ID del avión a eliminar: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            bool eliminado = BaseDeDatos.EliminarAvion(id);
            Console.WriteLine(eliminado ? "Avión eliminado correctamente." : "No se encontró avión con ese ID.");
        }

        static void CrearAeropuerto()
        {
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();
            Console.Write("Ciudad: ");
            string ciudad = Console.ReadLine();

            Console.Write("Cantidad de pistas: ");
            if (!int.TryParse(Console.ReadLine(), out int pistas))
            {
                Console.WriteLine("Cantidad inválida.");
                return;
            }

            Console.Write("Año de inauguración: ");
            if (!int.TryParse(Console.ReadLine(), out int año))
            {
                Console.WriteLine("Año inválido.");
                return;
            }

            var aeropuerto = new Aeropuerto(nombre, ciudad, pistas, año);
            BaseDeDatos.Aeropuertos.Add(aeropuerto);
            Console.WriteLine("Aeropuerto creado correctamente.");
        }

        static void VerTodosAeropuertos()
        {
            if (BaseDeDatos.Aeropuertos.Count == 0)
            {
                Console.WriteLine("No hay aeropuertos registrados.");
                return;
            }

            foreach (var a in BaseDeDatos.Aeropuertos)
                a.Imprimir();
        }

        static void ConsultarAeropuertoPorId()
        {
            Console.Write("ID del aeropuerto: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            var aeropuerto = BaseDeDatos.ConsultarAeropuertoPorId(id);
            if (aeropuerto != null)
                aeropuerto.Imprimir();
            else
                Console.WriteLine("No se encontró el aeropuerto con ese ID.");
        }

        static void ModificarAeropuerto()
        {
            Console.Write("ID del aeropuerto a modificar: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            var aeropuerto = BaseDeDatos.ConsultarAeropuertoPorId(id);
            if (aeropuerto == null)
            {
                Console.WriteLine("No existe aeropuerto con ese ID.");
                return;
            }

            Console.Write("Nuevo nombre: ");
            string nombre = Console.ReadLine();
            Console.Write("Nueva ciudad: ");
            string ciudad = Console.ReadLine();

            Console.Write("Nueva cantidad de pistas: ");
            if (!int.TryParse(Console.ReadLine(), out int pistas))
            {
                Console.WriteLine("Cantidad inválida.");
                return;
            }

            Console.Write("Nuevo año de inauguración: ");
            if (!int.TryParse(Console.ReadLine(), out int año))
            {
                Console.WriteLine("Año inválido.");
                return;
            }

            bool modificado = BaseDeDatos.ModificarAeropuerto(id, nombre, ciudad, pistas, año);
            Console.WriteLine(modificado ? "Aeropuerto modificado correctamente." : "Error al modificar el aeropuerto.");
        }

        static void EliminarAeropuerto()
        {
            Console.Write("ID del aeropuerto a eliminar: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            bool eliminado = BaseDeDatos.EliminarAeropuerto(id);
            Console.WriteLine(eliminado ? "Aeropuerto eliminado correctamente." : "No se encontró aeropuerto con ese ID.");
        }
    }
}