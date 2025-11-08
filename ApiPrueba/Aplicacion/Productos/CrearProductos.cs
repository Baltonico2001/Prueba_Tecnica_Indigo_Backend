using ApiPrueba.Dominio;

namespace ApiPrueba.Aplicacion.Productos
{
    public class CrearProductos
    {
        private readonly IRepositorioProducto _repo;

        public CrearProductos(IRepositorioProducto repo)
        {
            _repo = repo;
        }

        public async Task EjecutarAsync(Producto producto)
        {   
            await _repo.AgregarAsync(producto);
        }
    }
}