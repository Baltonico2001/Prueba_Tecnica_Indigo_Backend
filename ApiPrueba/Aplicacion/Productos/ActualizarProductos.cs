using ApiPrueba.Dominio;

namespace ApiPrueba.Aplicacion.Productos
{
    public class ActualizarProductos
    {
        private readonly IRepositorioProducto _repo;

        public ActualizarProductos(IRepositorioProducto repo)
        {
            _repo = repo;
        }

        public async Task EjecutarAsync(Producto producto)
        {
            await _repo.ActualizarAsync(producto);
        }
    }
}