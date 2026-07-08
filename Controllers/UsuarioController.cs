// Controllers/UsuarioController.cs
using Microsoft.AspNetCore.Mvc;
using ApiTiendaRopa.Models;
using ApiTiendaRopa.Services;

namespace ApiTiendaRopa.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly UsuarioService _service;

        public UsuarioController(UsuarioService service)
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
            var usuario = _service.ObtenerPorId(id);
            if (usuario == null) return NotFound();
            return Ok(usuario);
        }

        [HttpGet("buscar-cedula/{cedula}")]
        public IActionResult BuscarPorCedula(string cedula)
        {
            var usuario = _service.BuscarPorCedula(cedula);
            if (usuario == null) return NotFound(new { mensaje = "No se encontró un usuario con esa cédula" });
            return Ok(usuario);
        }

        [HttpPost]
        public IActionResult Crear([FromBody] Usuario usuario)
        {
            _service.Crear(usuario);
            return Ok(new { mensaje = "Usuario creado correctamente" });
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var usuario = _service.ValidarLogin(request.Correo, request.Contrasena);
            if (usuario == null)
            {
                return Unauthorized(new { mensaje = "Correo o contraseña incorrectos" });
            }
            return Ok(usuario);
        }

        [HttpPut("{id}")]
        public IActionResult Actualizar(int id, [FromBody] Usuario usuario)
        {
            usuario.Id = id;
            _service.Actualizar(usuario);
            return Ok(new { mensaje = "Usuario actualizado correctamente" });
        }

        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            _service.Eliminar(id);
            return Ok(new { mensaje = "Usuario eliminado correctamente" });
        }
    }
}