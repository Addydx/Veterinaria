using Microsoft.AspNetCore.Mvc;
using Veterinaria.Services;
using Veterinaria.DTOs;

namespace Veterinaria.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConsultasController : ControllerBase
    {
        private readonly IVeterinariaService _veterinariaService;

        public ConsultasController(IVeterinariaService veterinariaService)
        {
            _veterinariaService = veterinariaService;
        }

        [HttpPost]
        public IActionResult RealizarConsulta(ConsultaCreateDTO consultaDto)
        {
            try
            {
                var registro = _veterinariaService.RealizarConsulta(consultaDto);
                return Ok(registro);
            }
            catch (System.ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}