using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvionExamen.Clases
{
    [Serializable]
    public class Avion
    {
        private static int ultimoId = 0;

        public int Id { get; private set; }
        public string Modelo { get; set; }
        public string Marca { get; set; }
        public int Capacidad { get; set; }
        public int VelocidadMaxima { get; set; }

        public Avion(string modelo, string marca, int capacidad, int velocidadMaxima)
        {
            Id = ++ultimoId;
            Modelo = modelo;
            Marca = marca;
            Capacidad = capacidad;
            VelocidadMaxima = velocidadMaxima;
        }

        public static void ActualizarUltimoId(int id) => ultimoId = id;

        public void Imprimir()
        {
            Console.WriteLine($"ID: {Id} | Modelo: {Modelo} | Marca: {Marca} | Capacidad: {Capacidad} | Vel. Máx: {VelocidadMaxima} km/h");
        }
    }
}