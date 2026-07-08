// Controllers/RolController.cs
using Microsoft.AspNetCore.Mvc;
using ApiTiendaRopa.Models;
using ApiTiendaRopa.Services;

namespace ApiTiendaRopa.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RolController : ControllerBase
    {
        private readonly RolService _service;

        public RolController(RolService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult ObtenerTodos()
        {
            return Ok(_service.ObtenerTodos());
        }

        [HttpGet("{id}")]
        public IActionResult ObtenerPorId(int id)
        {
            var rol = _service.ObtenerPorId(id);
            if (rol == null) return NotFound();
            return Ok(rol);
        }

        [HttpPost]
        public IActionResult Crear([FromBody] Rol rol)
        {
            _service.Crear(rol);
            return Ok(new { mensaje = "Rol creado correctamente" });
        }
    }
}