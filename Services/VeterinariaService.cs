using System;
using System.Collections.Generic;
using System.Linq;
using Veterinaria.Models;
using Veterinaria.DTOs;

namespace Veterinaria.Services
{
    public class VeterinariaService : IVeterinariaService
    {
        private readonly List<Dueno> _duenos;
        private readonly List<Veterinario> _veterinarios;
        private readonly List<Mascota> _mascotas;
        private readonly List<RegistroClinico> _registros;
        private int _nextId = 1;

        public VeterinariaService()
        {
            _duenos = new List<Dueno>();
            _veterinarios = new List<Veterinario>();
            _mascotas = new List<Mascota>();
            _registros = new List<RegistroClinico>();
            
            CargarDatosEjemplo();
        }

        // Dueños
        public IEnumerable<Dueno> GetDuenos() => _duenos;
        
        public Dueno? GetDueno(int id) => _duenos.FirstOrDefault(d => d.Id == id);
        
        public Dueno CreateDueno(DuenoCreateDTO duenoDto)
        {
            var dueno = new Dueno
            {
                Id = _nextId++,
                Nombre = duenoDto.Nombre,
                Telefono = duenoDto.Telefono,
                Email = duenoDto.Email
            };
            _duenos.Add(dueno);
            return dueno;
        }

        // Mascotas
        public IEnumerable<Mascota> GetMascotas() => _mascotas;
        
        public Mascota? GetMascota(int id) => _mascotas.FirstOrDefault(m => m.Id == id);
        
        public Gato CreateGato(GatoCreateDTO gatoDto)
        {
            var gato = new Gato
            {
                Id = _nextId++,
                Nombre = gatoDto.Nombre,
                Edad = gatoDto.Edad,
                Peso = gatoDto.Peso,
                DuenoId = gatoDto.DuenoId,
                ColorPelaje = gatoDto.ColorPelaje,
                EsIndoor = gatoDto.EsIndoor
            };
            
            _mascotas.Add(gato);
            
            // Agregar mascota al dueño
            var dueno = GetDueno(gatoDto.DuenoId);
            if (dueno != null)
            {
                dueno.AgregarMascota(gato);
            }
            
            return gato;
        }
        
        public Ave CreateAve(AveCreateDTO aveDto)
        {
            var ave = new Ave
            {
                Id = _nextId++,
                Nombre = aveDto.Nombre,
                Edad = aveDto.Edad,
                Peso = aveDto.Peso,
                DuenoId = aveDto.DuenoId,
                Especie = aveDto.Especie,
                PuedeHablar = aveDto.PuedeHablar
            };
            
            _mascotas.Add(ave);
            
            var dueno = GetDueno(aveDto.DuenoId);
            if (dueno != null)
            {
                dueno.AgregarMascota(ave);
            }
            
            return ave;
        }
        
        public Reptil CreateReptil(ReptilCreateDTO reptilDto)
        {
            var reptil = new Reptil
            {
                Id = _nextId++,
                Nombre = reptilDto.Nombre,
                Edad = reptilDto.Edad,
                Peso = reptilDto.Peso,
                DuenoId = reptilDto.DuenoId,
                Tipo = reptilDto.TipoReptil,
                EsVenenoso = reptilDto.EsVenenoso
            };
            
            _mascotas.Add(reptil);
            
            var dueno = GetDueno(reptilDto.DuenoId);
            if (dueno != null)
            {
                dueno.AgregarMascota(reptil);
            }
            
            return reptil;
        }

        // Veterinarios
        public IEnumerable<Veterinario> GetVeterinarios() => _veterinarios;
        
        public Veterinario? GetVeterinario(int id) => _veterinarios.FirstOrDefault(v => v.Id == id);
        
        public Veterinario CreateVeterinario(Veterinario veterinario)
        {
            veterinario.Id = _nextId++;
            _veterinarios.Add(veterinario);
            return veterinario;
        }

        // Consultas
        public RegistroClinico RealizarConsulta(ConsultaCreateDTO consultaDto)
        {
            var mascota = GetMascota(consultaDto.MascotaId);
            var veterinario = GetVeterinario(consultaDto.VeterinarioId);
            
            if (mascota == null || veterinario == null)
                throw new ArgumentException("Mascota o Veterinario no encontrado");
            
            var servicio = new ServicioMedico
            {
                Id = _nextId++,
                Fecha = DateTime.Now,
                Descripcion = consultaDto.DescripcionServicio,
                Detalles = $"Diagnóstico: {consultaDto.Diagnostico}"
            };
            
            var registro = new RegistroClinico
            {
                Id = _nextId++,
                Fecha = DateTime.Now,
                Diagnostico = consultaDto.Diagnostico,
                Tratamiento = consultaDto.Tratamiento,
                ServicioRelacionado = servicio,
                MascotaId = consultaDto.MascotaId,
                VeterinarioId = consultaDto.VeterinarioId
            };
            
            mascota.Historial.AgregarRegistro(registro);
            veterinario.RealizarServicio(servicio);
            _registros.Add(registro);
            
            return registro;
        }

        // Historial
        public IEnumerable<RegistroClinico> GetHistorialMascota(int mascotaId)
        {
            var mascota = GetMascota(mascotaId);
            return mascota?.GetHistorial() ?? new List<RegistroClinico>();
        }

        private void CargarDatosEjemplo()
        {
            // Datos de ejemplo
            var dueno1 = CreateDueno(new DuenoCreateDTO 
            { 
                Nombre = "Juan Pérez", 
                Telefono = "123456789", 
                Email = "juan@email.com" 
            });
            
            var dueno2 = CreateDueno(new DuenoCreateDTO 
            { 
                Nombre = "María García", 
                Telefono = "987654321", 
                Email = "maria@email.com" 
            });

            var vet1 = CreateVeterinario(new Veterinario 
            { 
                Nombre = "Dr. Roberto Silva", 
                Matricula = "VET-001" 
            });
            
            var vet2 = CreateVeterinario(new Veterinario 
            { 
                Nombre = "Dra. Ana López", 
                Matricula = "VET-002" 
            });

            // Crear especialidades primero
            var especialidad1 = new Especialidad("Cirugía", "Especialista en cirugía animal");
            var especialidad2 = new Especialidad("Dermatología", "Especialista en piel animal");
            
            vet1.AgregarEspecialidad(especialidad1);
            vet2.AgregarEspecialidad(especialidad2);

            CreateGato(new GatoCreateDTO 
            { 
                Nombre = "Michi", 
                Edad = 3, 
                Peso = 4.5f, 
                DuenoId = dueno1.Id,
                ColorPelaje = "Gris", 
                EsIndoor = true,
                Tipo = "Gato"
            });

            CreateAve(new AveCreateDTO 
            { 
                Nombre = "Loro", 
                Edad = 2, 
                Peso = 0.8f, 
                DuenoId = dueno2.Id,
                Especie = "Guacamayo", 
                PuedeHablar = true,
                Tipo = "Ave"
            });

            CreateReptil(new ReptilCreateDTO 
            { 
                Nombre = "Python", 
                Edad = 1, 
                Peso = 2.3f, 
                DuenoId = dueno1.Id,
                TipoReptil = "Serpiente", 
                EsVenenoso = false,
                Tipo = "Reptil"
            });
        }
    }
}