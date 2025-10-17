using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Veterinaria.Services;
using Veterinaria.Models;
using Veterinaria.DTOs;

namespace Veterinaria.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MascotasController : ControllerBase
    {
        private readonly IVeterinariaService _veterinariaService;

        public MascotasController(IVeterinariaService veterinariaService)
        {
            _veterinariaService = veterinariaService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Mascota>> GetMascotas()
        {
            return Ok(_veterinariaService.GetMascotas());
        }

        [HttpGet("{id}")]
        public ActionResult<Mascota> GetMascota(int id)
        {
            var mascota = _veterinariaService.GetMascota(id);
            if (mascota == null)
                return NotFound();
            
            return Ok(mascota);
        }

        [HttpPost("gato")]
        public ActionResult<Gato> CreateGato(GatoCreateDTO gatoDto)
        {
            var gato = _veterinariaService.CreateGato(gatoDto);
            return CreatedAtAction(nameof(GetMascota), new { id = gato.Id }, gato);
        }

        [HttpPost("ave")]
        public ActionResult<Ave> CreateAve(AveCreateDTO aveDto)
        {
            var ave = _veterinariaService.CreateAve(aveDto);
            return CreatedAtAction(nameof(GetMascota), new { id = ave.Id }, ave);
        }

        [HttpPost("reptil")]
        public ActionResult<Reptil> CreateReptil(ReptilCreateDTO reptilDto)
        {
            var reptil = _veterinariaService.CreateReptil(reptilDto);
            return CreatedAtAction(nameof(GetMascota), new { id = reptil.Id }, reptil);
        }

        [HttpGet("{id}/historial")]
        public ActionResult<IEnumerable<RegistroClinico>> GetHistorial(int id)
        {
            var historial = _veterinariaService.GetHistorialMascota(id);
            return Ok(historial);
        }
    }
}