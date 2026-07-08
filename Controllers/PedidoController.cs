// Controllers/PedidoController.cs
using Microsoft.AspNetCore.Mvc;
using ApiTiendaRopa.Models;
using ApiTiendaRopa.Services;

namespace ApiTiendaRopa.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidoController : ControllerBase
    {
        private readonly PedidoService _service;

        public PedidoController(PedidoService service)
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
            var pedido = _service.ObtenerPorId(id);
            if (pedido == null) return NotFound();
            return Ok(pedido);
        }

        [HttpGet("usuario/{idUsuario}")]
        public IActionResult ObtenerPorUsuario(int idUsuario)
        {
            return Ok(_service.ObtenerPorUsuario(idUsuario));
        }

        [HttpPost]
        public IActionResult Crear([FromBody] Pedido pedido)
        {
            var nuevoId = _service.Crear(pedido);
            return Ok(new { mensaje = "Pedido creado correctamente", id = nuevoId });
        }

        [HttpPut("{id}")]
        public IActionResult Actualizar(int id, [FromBody] Pedido pedido)
        {
            pedido.Id = id;
            _service.Actualizar(pedido);
            return Ok(new { mensaje = "Pedido actualizado correctamente" });
        }

        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            _service.Eliminar(id);
            return Ok(new { mensaje = "Pedido eliminado correctamente" });
        }
    }
}