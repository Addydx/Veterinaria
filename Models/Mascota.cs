using System.Collections.Generic;
using System.Linq;

namespace Veterinaria.Models
{
    public abstract class Mascota
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public float Peso { get; set; }
        public HistorialClinico Historial { get; set; }
        public int DuenoId { get; set; }

        protected Mascota() 
        {
            Historial = new HistorialClinico();
        }

        protected Mascota(string nombre, int edad, float peso)
        {
            Nombre = nombre;
            Edad = edad;
            Peso = peso;
            Historial = new HistorialClinico();
        }

        public List<RegistroClinico> GetHistorial()
        {
            return Historial.ObtenerRegistros();
        }

        public abstract string ObtenerTipo();
    }
}