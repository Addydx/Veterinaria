namespace Veterinaria.Models
{
    public class Reptil : Mascota
    {
        public string Tipo { get; set; }
        public bool EsVenenoso { get; set; }

        public Reptil() { }

        public Reptil(string nombre, int edad, float peso, string tipo, bool esVenenoso) 
            : base(nombre, edad, peso)
        {
            Tipo = tipo;
            EsVenenoso = esVenenoso;
        }

        public override string ObtenerTipo()
        {
            return "Reptil";
        }
    }
}