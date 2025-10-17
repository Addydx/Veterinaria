using System.Collections.Generic;
using System.Linq;

namespace Veterinaria.Models
{
    public class HistorialClinico
    {
        public int Id { get; set; }
        //mascotaid
        public int MascotaID { get; set; }
        //registroclinico
        public List<RegistroClinico> Registros { get; set; }

        //es
        public HistorialClinico()
        {
            Registros = new List<RegistroClinico>();
        }
        //
        public void AgregarRegistro(RegistroClinico registro)
        {
            Registros.Add(registro);
        }

        public List<RegistroClinico> ObtenerRegistros()
        {
            return Registros.OrderByDescending(r => r.Fecha).ToList();
        }
    }
}