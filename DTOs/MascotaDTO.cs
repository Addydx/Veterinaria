namespace Veterinaria.DTOs
{
    public class MascotaDTO
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public int Edad { get; set; }
        public float Peso { get; set; }
        public required string Tipo { get; set; }
        public int DuenoId { get; set; }
    }

    public class GatoCreateDTO : MascotaDTO
    {
        public required string ColorPelaje { get; set; }
        public bool EsIndoor { get; set; }
    }

    public class AveCreateDTO : MascotaDTO
    {
        public required string Especie { get; set; }
        public bool PuedeHablar { get; set; }
    }

    public class ReptilCreateDTO : MascotaDTO
    {
        public required string TipoReptil { get; set; }
        public bool EsVenenoso { get; set; }
    }
}