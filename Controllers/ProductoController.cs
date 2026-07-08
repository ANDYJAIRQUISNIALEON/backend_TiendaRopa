using Microsoft.AspNetCore.Mvc;
using ApiTiendaRopa.Models;
using ApiTiendaRopa.Services;
using System.IO;
using System.Threading.Tasks;

namespace ApiTiendaRopa.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductoController : ControllerBase
    {
        private readonly ProductoService _service;

        public ProductoController(ProductoService service)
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
            var producto = _service.ObtenerPorId(id);

            if (producto == null)
                return NotFound();

            return Ok(producto);
        }

        [HttpPost]
        public IActionResult Crear([FromBody] Producto producto)
        {
            var nuevoId = _service.Crear(producto);

            return Ok(new
            {
                mensaje = "Producto creado correctamente",
                id = nuevoId
            });
        }

        [HttpPut("{id}")]
        public IActionResult Actualizar(int id, [FromBody] Producto producto)
        {
            producto.Id = id;
            _service.Actualizar(producto);

            return Ok(new
            {
                mensaje = "Producto actualizado correctamente"
            });
        }

        [HttpPost("subir-imagen/{id}")]
        public async Task<IActionResult> SubirImagen(int id, IFormFile archivo)
        {
            if (archivo == null || archivo.Length == 0)
                return BadRequest(new { mensaje = "No se envió ninguna imagen" });

            var nombreArchivo = $"producto_{id}{Path.GetExtension(archivo.FileName)}";

            var rutaCarpeta = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "imagenes");

            if (!Directory.Exists(rutaCarpeta))
                Directory.CreateDirectory(rutaCarpeta);

            var rutaCompleta = Path.Combine(rutaCarpeta, nombreArchivo);

            using (var stream = new FileStream(rutaCompleta, FileMode.Create))
            {
                await archivo.CopyToAsync(stream);
            }

            _service.ActualizarImagen(id, nombreArchivo);

            return Ok(new
            {
                mensaje = "Imagen subida correctamente",
                imagenUrl = nombreArchivo
            });
        }

        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            _service.Eliminar(id);

            return Ok(new
            {
                mensaje = "Producto eliminado correctamente"
            });
        }
    }
}