using LiteDB;

namespace Veterinaria.Models
{
    public class DuenoLite
    {
        [BsonId]
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    public class MascotaLite
    {
        [BsonId]
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int Edad { get; set; }
        public float Peso { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public int DuenoId { get; set; }
        
        // Campos específicos por tipo
        public string? ColorPelaje { get; set; }
        public bool? EsIndoor { get; set; }
        public string? Especie { get; set; }
        public bool? PuedeHablar { get; set; }
        public string? TipoReptil { get; set; }
        public bool? EsVenenoso { get; set; }
    }

    public class VeterinarioLite
    {
        [BsonId]
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Matricula { get; set; } = string.Empty;
        public List<string> Especialidades { get; set; } = new();
    }

    public class RegistroClinicoLite
    {
        [BsonId]
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Diagnostico { get; set; } = string.Empty;
        public string Tratamiento { get; set; } = string.Empty;
        public int MascotaId { get; set; }
        public int VeterinarioId { get; set; }
    }
}