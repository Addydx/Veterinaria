using System.Collections.Generic;
using System.Linq;

namespace Veterinaria.Models
{
    public class Veterinario
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Matricula { get; set; }
        public List<Especialidad> Especialidades { get; set; }
        public List<ServicioMedico> ServiciosRealizados { get; set; }

        public Veterinario()
        {
            Especialidades = new List<Especialidad>();
            ServiciosRealizados = new List<ServicioMedico>();
        }

        public Veterinario(string nombre, string matricula)
        {
            Nombre = nombre;
            Matricula = matricula;
            Especialidades = new List<Especialidad>();
            ServiciosRealizados = new List<ServicioMedico>();
        }

        public void AgregarEspecialidad(Especialidad especialidad)
        {
            Especialidades.Add(especialidad);
        }

        public void RealizarServicio(ServicioMedico servicio)
        {
            ServiciosRealizados.Add(servicio);
        }

        public bool TieneEspecialidad(string especialidad)
        {
            return Especialidades.Any(e => e.Nombre.ToLower() == especialidad.ToLower());
        }
    }
}