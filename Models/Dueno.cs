using System.Collections.Generic;
using System.Linq;

namespace Veterinaria.Models
{
    public class Dueno
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public List<Mascota> Mascotas { get; set; }

        public Dueno()
        {
            Mascotas = new List<Mascota>();
        }

        public Dueno(string nombre, string telefono, string email)
        {
            Nombre = nombre;
            Telefono = telefono;
            Email = email;
            Mascotas = new List<Mascota>();
        }

        public void AgregarMascota(Mascota mascota)
        {
            Mascotas.Add(mascota);
        }

        public List<Mascota> ObtenerMascotas()
        {
            return Mascotas;
        }

        public Mascota BuscarMascota(string nombre)
        {
            return Mascotas.FirstOrDefault(m => m.Nombre.ToLower() == nombre.ToLower());
        }

        public Mascota BuscarMascota(int id)
        {
            return Mascotas.FirstOrDefault(m => m.Id == id);
        }
    }
}