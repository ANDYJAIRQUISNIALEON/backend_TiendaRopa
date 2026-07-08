// Controllers/PedidoDetalleController.cs
using Microsoft.AspNetCore.Mvc;
using ApiTiendaRopa.Models;
using ApiTiendaRopa.Services;

namespace ApiTiendaRopa.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidoDetalleController : ControllerBase
    {
        private readonly PedidoDetalleService _service;

        public PedidoDetalleController(PedidoDetalleService service)
        {
            _service = service;
        }

        [HttpGet("pedido/{idPedido}")]
        public IActionResult ObtenerPorPedido(int idPedido)
        {
            return Ok(_service.ObtenerPorPedido(idPedido));
        }

        [HttpPost]
        public IActionResult Crear([FromBody] PedidoDetalle detalle)
        {
            _service.Crear(detalle);
            return Ok(new { mensaje = "Detalle agregado correctamente" });
        }

        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            _service.Eliminar(id);
            return Ok(new { mensaje = "Detalle eliminado correctamente" });
        }
    }
}