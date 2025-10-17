using System.Collections.Generic;
using Veterinaria.Models;
using Veterinaria.DTOs;

namespace Veterinaria.Services
{
    public interface IVeterinariaService
    {
        // Dueños
        IEnumerable<Dueno> GetDuenos();
        Dueno GetDueno(int id);
        Dueno CreateDueno(DuenoCreateDTO duenoDto);
        
        // Mascotas
        IEnumerable<Mascota> GetMascotas();
        Mascota GetMascota(int id);
        Gato CreateGato(GatoCreateDTO gatoDto);
        Ave CreateAve(AveCreateDTO aveDto);
        Reptil CreateReptil(ReptilCreateDTO reptilDto);
        
        // Veterinarios
        IEnumerable<Veterinario> GetVeterinarios();
        Veterinario GetVeterinario(int id);
        Veterinario CreateVeterinario(Veterinario veterinario);
        
        // Consultas
        RegistroClinico RealizarConsulta(ConsultaCreateDTO consultaDto);
        
        // Historial
        IEnumerable<RegistroClinico> GetHistorialMascota(int mascotaId);
    }
}