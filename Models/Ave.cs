namespace Veterinaria.Models
{
    public class Ave : Mascota
    {
        public string Especie { get; set; }
        public bool PuedeHablar { get; set; }

        public Ave() { }

        public Ave(string nombre, int edad, float peso, string especie, bool puedeHablar) 
            : base(nombre, edad, peso)
        {
            Especie = especie;
            PuedeHablar = puedeHablar;
        }

        public override string ObtenerTipo()
        {
            return "Ave";
        }
    }
}