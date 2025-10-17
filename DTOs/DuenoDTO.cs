namespace Veterinaria.DTOs
{
    public class DuenoDTO
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public required string Telefono { get; set; }
        public required string Email { get; set; }
    }

    public class DuenoCreateDTO
    {
        public required string Nombre { get; set; }
        public required string Telefono { get; set; }
        public required string Email { get; set; }
    }
}