using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace AvionExamen.Clases
{
    public static class BaseDeDatos
    {
        public static List<Avion> Aviones = new List<Avion>();
        public static List<Aeropuerto> Aeropuertos = new List<Aeropuerto>();

        private static readonly string pathAviones = "aviones.dat";
        private static readonly string pathAeropuertos = "aeropuertos.dat";

        public static void GuardarDatos()
        {
            GuardarLista(pathAviones, Aviones);
            GuardarLista(pathAeropuertos, Aeropuertos);
        }

        public static void CargarDatos()
        {
            Aviones = CargarLista<Avion>(pathAviones);
            Aeropuertos = CargarLista<Aeropuerto>(pathAeropuertos);

            if (Aviones.Count > 0)
                Avion.ActualizarUltimoId(Aviones.Max(a => a.Id));

            if (Aeropuertos.Count > 0)
                Aeropuerto.ActualizarUltimoId(Aeropuertos.Max(a => a.Id));
        }

        private static void GuardarLista<T>(string path, List<T> lista)
        {
            try
            {
                using (FileStream fs = new FileStream(path, FileMode.Create))
                {
                    BinaryFormatter bf = new BinaryFormatter();
#pragma warning disable SYSLIB0011
                    bf.Serialize(fs, lista);
#pragma warning restore SYSLIB0011
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar {typeof(T).Name}s: {ex.Message}");
            }
        }

        private static List<T> CargarLista<T>(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    using (FileStream fs = new FileStream(path, FileMode.Open))
                    {
                        BinaryFormatter bf = new BinaryFormatter();
#pragma warning disable SYSLIB0011
                        return (List<T>)bf.Deserialize(fs);
#pragma warning restore SYSLIB0011
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar {typeof(T).Name}s: {ex.Message}");
            }
            return new List<T>();
        }

        public static Avion ConsultarAvionPorId(int id) => Aviones.FirstOrDefault(a => a.Id == id);

        public static bool ModificarAvion(int id, string modelo, string marca, int capacidad, int velocidad)
        {
            var avion = ConsultarAvionPorId(id);
            if (avion == null) return false;

            avion.Modelo = modelo;
            avion.Marca = marca;
            avion.Capacidad = capacidad;
            avion.VelocidadMaxima = velocidad;
            return true;
        }

        public static bool EliminarAvion(int id)
        {
            return Aviones.RemoveAll(a => a.Id == id) > 0;
        }

        public static Aeropuerto ConsultarAeropuertoPorId(int id) => Aeropuertos.FirstOrDefault(a => a.Id == id);

        public static bool ModificarAeropuerto(int id, string nombre, string ciudad, int pistas, int año)
        {
            var aeropuerto = ConsultarAeropuertoPorId(id);
            if (aeropuerto == null) return false;

            aeropuerto.Nombre = nombre;
            aeropuerto.Ciudad = ciudad;
            aeropuerto.Pistas = pistas;
            aeropuerto.AñoInauguracion = año;
            aeropuerto.CodigoIATA = Aeropuerto.GenerarCodigoIATAStatic(nombre);
            return true;
        }

        public static bool EliminarAeropuerto(int id)
        {
            return Aeropuertos.RemoveAll(a => a.Id == id) > 0;
        }
    }
}