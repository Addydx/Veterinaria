using System.Text.Json.Serialization;
using System.Collections.Generic;
using System.Linq;

namespace Veterinaria.Models
{
    [JsonDerivedType(typeof(Gato), typeDiscriminator: "gato")]
    [JsonDerivedType(typeof(Ave), typeDiscriminator: "ave")]
    [JsonDerivedType(typeof(Reptil), typeDiscriminator: "reptil")]
    public abstract class Mascota
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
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