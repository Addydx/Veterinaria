using System;

namespace Veterinaria.Models
{
    public class RegistroClinico
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Diagnostico { get; set; }
        public string Tratamiento { get; set; }
        public ServicioMedico ServicioRelacionado { get; set; }
        public int MascotaId { get; set; }
        public int VeterinarioId { get; set; }

        public RegistroClinico() { }

        public RegistroClinico(DateTime fecha, string diagnostico, string tratamiento, ServicioMedico servicioRelacionado)
        {
            Fecha = fecha;
            Diagnostico = diagnostico;
            Tratamiento = tratamiento;
            ServicioRelacionado = servicioRelacionado;
        }
    }
}