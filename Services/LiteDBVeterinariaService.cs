using LiteDB;
using Veterinaria.Models;
using Veterinaria.DTOs;

namespace Veterinaria.Services
{
    public class LiteDBVeterinariaService : IVeterinariaService
    {
        private readonly ILiteDatabase _db;
        
        private ILiteCollection<DuenoLite> Duenos => _db.GetCollection<DuenoLite>("duenos");
        private ILiteCollection<MascotaLite> Mascotas => _db.GetCollection<MascotaLite>("mascotas");
        private ILiteCollection<VeterinarioLite> Veterinarios => _db.GetCollection<VeterinarioLite>("veterinarios");
        private ILiteCollection<RegistroClinicoLite> Registros => _db.GetCollection<RegistroClinicoLite>("registros");

        public LiteDBVeterinariaService()
        {
            _db = new LiteDatabase("veterinaria.db");
            Console.WriteLine($"✅ Base de datos creada en: {Path.GetFullPath("veterinaria.db")}");
            CargarDatosEjemplo();
        }

        // Dueños
        public IEnumerable<Dueno> GetDuenos()
        {
            return Duenos.FindAll().Select(d => new Dueno
            {
                Id = d.Id,
                Nombre = d.Nombre,
                Telefono = d.Telefono,
                Email = d.Email,
                Mascotas = new List<Mascota>()
            });
        }

        public Dueno? GetDueno(int id)
        {
            var duenoLite = Duenos.FindById(id);
            if (duenoLite == null) return null;

            return new Dueno
            {
                Id = duenoLite.Id,
                Nombre = duenoLite.Nombre,
                Telefono = duenoLite.Telefono,
                Email = duenoLite.Email,
                Mascotas = new List<Mascota>()
            };
        }

        public Dueno CreateDueno(DuenoCreateDTO duenoDto)
        {
            var duenoLite = new DuenoLite
            {
                Nombre = duenoDto.Nombre,
                Telefono = duenoDto.Telefono,
                Email = duenoDto.Email
            };
            
            duenoLite.Id = Duenos.Insert(duenoLite);
            Console.WriteLine($"✅ Dueño guardado en BD: {duenoLite.Nombre} (ID: {duenoLite.Id})");
            
            return new Dueno
            {
                Id = duenoLite.Id,
                Nombre = duenoLite.Nombre,
                Telefono = duenoLite.Telefono,
                Email = duenoLite.Email,
                Mascotas = new List<Mascota>()
            };
        }

        // Mascotas - CORREGIDO: Convertir según el tipo real
        public IEnumerable<Mascota> GetMascotas()
        {
            return Mascotas.FindAll().Select(ConvertToMascota);
        }

        public Mascota? GetMascota(int id)
        {
            var mascotaLite = Mascotas.FindById(id);
            return mascotaLite != null ? ConvertToMascota(mascotaLite) : null;
        }

        // Método para convertir MascotaLite a Mascota real
        private Mascota ConvertToMascota(MascotaLite mascotaLite)
        {
            return mascotaLite.Tipo switch
            {
                "Gato" => new Gato(mascotaLite.Nombre, mascotaLite.Edad, mascotaLite.Peso, 
                                  mascotaLite.ColorPelaje ?? "", mascotaLite.EsIndoor ?? false)
                {
                    Id = mascotaLite.Id,
                    DuenoId = mascotaLite.DuenoId
                },
                "Ave" => new Ave(mascotaLite.Nombre, mascotaLite.Edad, mascotaLite.Peso,
                                mascotaLite.Especie ?? "", mascotaLite.PuedeHablar ?? false)
                {
                    Id = mascotaLite.Id,
                    DuenoId = mascotaLite.DuenoId
                },
                "Reptil" => new Reptil(mascotaLite.Nombre, mascotaLite.Edad, mascotaLite.Peso,
                                      mascotaLite.TipoReptil ?? "", mascotaLite.EsVenenoso ?? false)
                {
                    Id = mascotaLite.Id,
                    DuenoId = mascotaLite.DuenoId
                },
                _ => throw new Exception($"Tipo de mascota no válido: {mascotaLite.Tipo}")
            };
        }

        public Gato CreateGato(GatoCreateDTO gatoDto)
        {
            var mascotaLite = new MascotaLite
            {
                Nombre = gatoDto.Nombre,
                Edad = gatoDto.Edad,
                Peso = gatoDto.Peso,
                Tipo = "Gato",
                DuenoId = gatoDto.DuenoId,
                ColorPelaje = gatoDto.ColorPelaje,
                EsIndoor = gatoDto.EsIndoor
            };
            
            mascotaLite.Id = Mascotas.Insert(mascotaLite);
            Console.WriteLine($"✅ Gato guardado en BD: {mascotaLite.Nombre} (ID: {mascotaLite.Id})");
            
            return new Gato(mascotaLite.Nombre, mascotaLite.Edad, mascotaLite.Peso, 
                           mascotaLite.ColorPelaje ?? "", mascotaLite.EsIndoor ?? false)
            {
                Id = mascotaLite.Id,
                DuenoId = mascotaLite.DuenoId
            };
        }

        public Ave CreateAve(AveCreateDTO aveDto)
        {
            var mascotaLite = new MascotaLite
            {
                Nombre = aveDto.Nombre,
                Edad = aveDto.Edad,
                Peso = aveDto.Peso,
                Tipo = "Ave",
                DuenoId = aveDto.DuenoId,
                Especie = aveDto.Especie,
                PuedeHablar = aveDto.PuedeHablar
            };
            
            mascotaLite.Id = Mascotas.Insert(mascotaLite);
            Console.WriteLine($"✅ Ave guardada en BD: {mascotaLite.Nombre} (ID: {mascotaLite.Id})");
            
            return new Ave(mascotaLite.Nombre, mascotaLite.Edad, mascotaLite.Peso,
                          mascotaLite.Especie ?? "", mascotaLite.PuedeHablar ?? false)
            {
                Id = mascotaLite.Id,
                DuenoId = mascotaLite.DuenoId
            };
        }

        public Reptil CreateReptil(ReptilCreateDTO reptilDto)
        {
            var mascotaLite = new MascotaLite
            {
                Nombre = reptilDto.Nombre,
                Edad = reptilDto.Edad,
                Peso = reptilDto.Peso,
                Tipo = "Reptil",
                DuenoId = reptilDto.DuenoId,
                TipoReptil = reptilDto.TipoReptil,
                EsVenenoso = reptilDto.EsVenenoso
            };
            
            mascotaLite.Id = Mascotas.Insert(mascotaLite);
            Console.WriteLine($"✅ Reptil guardado en BD: {mascotaLite.Nombre} (ID: {mascotaLite.Id})");
            
            return new Reptil(mascotaLite.Nombre, mascotaLite.Edad, mascotaLite.Peso,
                             mascotaLite.TipoReptil ?? "", mascotaLite.EsVenenoso ?? false)
            {
                Id = mascotaLite.Id,
                DuenoId = mascotaLite.DuenoId
            };
        }

        // Veterinarios
        public IEnumerable<Veterinario> GetVeterinarios()
        {
            return Veterinarios.FindAll().Select(v => new Veterinario(v.Nombre, v.Matricula)
            {
                Id = v.Id,
                Especialidades = v.Especialidades.Select(e => new Especialidad(e, "")).ToList()
            });
        }

        public Veterinario? GetVeterinario(int id)
        {
            var vetLite = Veterinarios.FindById(id);
            return vetLite != null ? new Veterinario(vetLite.Nombre, vetLite.Matricula)
            {
                Id = vetLite.Id,
                Especialidades = vetLite.Especialidades.Select(e => new Especialidad(e, "")).ToList()
            } : null;
        }

        public Veterinario CreateVeterinario(Veterinario veterinario)
        {
            var vetLite = new VeterinarioLite
            {
                Nombre = veterinario.Nombre,
                Matricula = veterinario.Matricula,
                Especialidades = veterinario.Especialidades.Select(e => e.Nombre).ToList()
            };
            
            vetLite.Id = Veterinarios.Insert(vetLite);
            Console.WriteLine($"✅ Veterinario guardado en BD: {vetLite.Nombre} (ID: {vetLite.Id})");
            
            return new Veterinario(vetLite.Nombre, vetLite.Matricula)
            {
                Id = vetLite.Id,
                Especialidades = vetLite.Especialidades.Select(e => new Especialidad(e, "")).ToList()
            };
        }

        // Consultas
        public RegistroClinico RealizarConsulta(ConsultaCreateDTO consultaDto)
        {
            var registroLite = new RegistroClinicoLite
            {
                Fecha = DateTime.Now,
                Diagnostico = consultaDto.Diagnostico,
                Tratamiento = consultaDto.Tratamiento,
                MascotaId = consultaDto.MascotaId,
                VeterinarioId = consultaDto.VeterinarioId
            };
            
            registroLite.Id = Registros.Insert(registroLite);
            Console.WriteLine($"✅ Consulta guardada en BD para mascota ID: {consultaDto.MascotaId}");
            
            return new RegistroClinico(
                registroLite.Fecha,
                registroLite.Diagnostico,
                registroLite.Tratamiento,
                new ServicioMedico(DateTime.Now, "Consulta", $"Mascota: {consultaDto.MascotaId}")
            )
            {
                Id = registroLite.Id,
                MascotaId = registroLite.MascotaId,
                VeterinarioId = registroLite.VeterinarioId
            };
        }

        // Historial
        public IEnumerable<RegistroClinico> GetHistorialMascota(int mascotaId)
        {
            var registros = Registros.Find(r => r.MascotaId == mascotaId).ToList();
            return registros.Select(r => new RegistroClinico(
                r.Fecha,
                r.Diagnostico,
                r.Tratamiento,
                new ServicioMedico(r.Fecha, "Consulta guardada", $"Mascota: {r.MascotaId}")
            )
            {
                Id = r.Id,
                MascotaId = r.MascotaId,
                VeterinarioId = r.VeterinarioId
            });
        }

        private void CargarDatosEjemplo()
        {
            if (!Duenos.FindAll().Any())
            {
                Console.WriteLine("📦 Cargando datos de ejemplo en la base de datos...");
                
                // Dueños de ejemplo
                var dueno1 = new DuenoLite { Nombre = "Juan Pérez", Telefono = "123456789", Email = "juan@email.com" };
                dueno1.Id = Duenos.Insert(dueno1);
                
                var dueno2 = new DuenoLite { Nombre = "María García", Telefono = "987654321", Email = "maria@email.com" };
                dueno2.Id = Duenos.Insert(dueno2);

                // Veterinarios de ejemplo
                var vet1 = new VeterinarioLite { Nombre = "Dr. Roberto Silva", Matricula = "VET-001", Especialidades = new List<string> { "Cirugía" } };
                vet1.Id = Veterinarios.Insert(vet1);
                
                var vet2 = new VeterinarioLite { Nombre = "Dra. Ana López", Matricula = "VET-002", Especialidades = new List<string> { "Dermatología" } };
                vet2.Id = Veterinarios.Insert(vet2);

                // Mascotas de ejemplo
                var gato = new MascotaLite { 
                    Nombre = "Michi", 
                    Edad = 3, 
                    Peso = 4.5f, 
                    Tipo = "Gato", 
                    DuenoId = dueno1.Id, 
                    ColorPelaje = "Gris", 
                    EsIndoor = true 
                };
                Mascotas.Insert(gato);
                
                var ave = new MascotaLite { 
                    Nombre = "Loro", 
                    Edad = 2, 
                    Peso = 0.8f, 
                    Tipo = "Ave", 
                    DuenoId = dueno2.Id, 
                    Especie = "Guacamayo", 
                    PuedeHablar = true 
                };
                Mascotas.Insert(ave);

                Console.WriteLine("✅ Datos de ejemplo cargados correctamente");
            }
        }
    }
}