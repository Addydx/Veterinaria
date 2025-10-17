using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Veterinaria.Services;
using Veterinaria.Models;

namespace Veterinaria.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VeterinariosController : ControllerBase
    {
        private readonly IVeterinariaService _veterinariaService;

        public VeterinariosController(IVeterinariaService veterinariaService)
        {
            _veterinariaService = veterinariaService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Veterinario>> GetVeterinarios()
        {
            return Ok(_veterinariaService.GetVeterinarios());
        }

        [HttpGet("{id}")]
        public ActionResult<Veterinario> GetVeterinario(int id)
        {
            var veterinario = _veterinariaService.GetVeterinario(id);
            if (veterinario == null)
                return NotFound();
            
            return Ok(veterinario);
        }

        [HttpPost]
        public ActionResult<Veterinario> CreateVeterinario(Veterinario veterinario)
        {
            var vet = _veterinariaService.CreateVeterinario(veterinario);
            return CreatedAtAction(nameof(GetVeterinario), new { id = vet.Id }, vet);
        }
    }
}