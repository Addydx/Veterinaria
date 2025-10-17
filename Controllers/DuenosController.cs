using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Veterinaria.Services;
using Veterinaria.Models;
using Veterinaria.DTOs;

namespace Veterinaria.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DuenosController : ControllerBase
    {
        private readonly IVeterinariaService _veterinariaService;

        public DuenosController(IVeterinariaService veterinariaService)
        {
            _veterinariaService = veterinariaService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Dueno>> GetDuenos()
        {
            return Ok(_veterinariaService.GetDuenos());
        }

        [HttpGet("{id}")]
        public ActionResult<Dueno> GetDueno(int id)
        {
            var dueno = _veterinariaService.GetDueno(id);
            if (dueno == null)
                return NotFound();
            
            return Ok(dueno);
        }

        [HttpPost]
        public ActionResult<Dueno> CreateDueno(DuenoCreateDTO duenoDto)
        {
            var dueno = _veterinariaService.CreateDueno(duenoDto);
            return CreatedAtAction(nameof(GetDueno), new { id = dueno.Id }, dueno);
        }
    }
}