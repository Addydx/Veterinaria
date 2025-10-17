namespace Veterinaria.DTOs
{
    public class ConsultaCreateDTO
    {
        public int MascotaId { get; set; }
        public int VeterinarioId { get; set; }
        public required string Diagnostico { get; set; }
        public required string Tratamiento { get; set; }
        public required string DescripcionServicio { get; set; }
    }
}