using System;

namespace Veterinaria.Models
{
    public class ServicioMedico
    {
        public int Id { get; set; }
        //fecha
        public DateTime Fecha { get; set; }
        //descripcion
        public string Descripcion { get; set; }
        //detalles
        public string Detalles { get; set; }


        //hacer constructor vacio 
        public ServicioMedico() { }
        
         //hacer constructor con todos los parametros
        public  ServicioMedico(DateTime fecha, String descripcion, string detalles)
        {
            Fecha = fecha;
            Descripcion = descripcion;
            Detalles = detalles;
        }


    }
}