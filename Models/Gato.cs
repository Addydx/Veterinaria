namespace Veterinaria.Models
{
    public class Gato : Mascota
    {
        public string ColorPelaje { get; set; }
        //que es indoor? si es de interior o exterior es decir si vive dentro de casa o fuera
        public bool EsIndoor { get; set; }

        //costructor vacio
        public Gato() { }
        public Gato(string nombre, int edad, float peso, string colorPelaje, bool esIndoor)
                    : base(nombre, edad, peso)
        {
            ColorPelaje = colorPelaje;
            EsIndoor = esIndoor;
        }

        public override string ObtenerTipo()
        {
            return "Gato";
        }
    }
}