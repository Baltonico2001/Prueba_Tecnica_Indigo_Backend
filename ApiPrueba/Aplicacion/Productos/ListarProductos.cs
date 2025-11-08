using ApiPrueba.Dominio;

namespace ApiPrueba.Aplicacion.Productos
{
    public class ListarProductos
    {
        private readonly IRepositorioProducto _repo;
        public ListarProductos(IRepositorioProducto repo) => _repo = repo;

        public async Task<List<Producto>> EjecutarAsync()
        {
            return await _repo.ObtenerTodosAsync();
        }
    }

}
