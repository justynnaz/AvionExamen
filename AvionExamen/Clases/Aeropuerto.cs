using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvionExamen.Clases
{
    [Serializable]
    public class Aeropuerto
    {
        private static int ultimoId = 0;

        public int Id { get; private set; }
        public string Nombre { get; set; }
        public string Ciudad { get; set; }
        public int Pistas { get; set; }
        public int AñoInauguracion { get; set; }
        public string CodigoIATA { get; set; }

        // Constructor que asigna Id automáticamente y genera Código IATA
        public Aeropuerto(string nombre, string ciudad, int pistas, int añoInauguracion)
        {
            Id = ++ultimoId;
            Nombre = nombre;
            Ciudad = ciudad;
            Pistas = pistas;
            AñoInauguracion = añoInauguracion;
            CodigoIATA = GenerarCodigoIATAStatic(nombre);
        }

        // Método estático para actualizar el último Id al cargar datos
        public static void ActualizarUltimoId(int id)
        {
            if (id > ultimoId)
                ultimoId = id;
        }

        // Método estático para generar el código IATA basado en el nombre
        public static string GenerarCodigoIATAStatic(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre) || nombre.Length < 3)
                return "XXX";
            return nombre.Substring(0, 3).ToUpper();
        }

        public void Imprimir()
        {
            Console.WriteLine("*******************************************");
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"Ciudad: {Ciudad}");
            Console.WriteLine($"Pistas: {Pistas}");
            Console.WriteLine($"Año de inauguración: {AñoInauguracion}");
            Console.WriteLine($"Código IATA: {CodigoIATA}");
        }
    }
}
