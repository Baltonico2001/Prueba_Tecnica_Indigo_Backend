using ApiPrueba.Aplicacion.Productos;
using ApiPrueba.Dominio;
using Microsoft.AspNetCore.Mvc;

namespace ApiPrueba.PresentacionFrontControllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly ListarProductos _listarProductos;
        private readonly CrearProductos _crearProducto;
        private readonly ActualizarProductos _actualizarProducto;
        private readonly EliminarProductos _eliminarProducto;

        public ProductosController(
            ListarProductos listarProductos,
            CrearProductos crearProducto,
            ActualizarProductos actualizarProducto,
            EliminarProductos eliminarProducto)
        {
            _listarProductos = listarProductos;
            _crearProducto = crearProducto;
            _actualizarProducto = actualizarProducto;
            _eliminarProducto = eliminarProducto;
        }

        // GET: api/productos
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var productos = await _listarProductos.EjecutarAsync();
            return Ok(productos);
        }

        // POST: api/productos
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Producto producto)
        {
            await _crearProducto.EjecutarAsync(producto);
            return Ok("Producto creado");
        }

        // PUT: api/productos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Producto producto)
        {
            producto.Id = id;
            await _actualizarProducto.EjecutarAsync(producto);
            return Ok("Producto actualizado");
        }

        // DELETE: api/productos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _eliminarProducto.EjecutarAsync(id);
            return Ok("Producto eliminado");
        }
    }
}