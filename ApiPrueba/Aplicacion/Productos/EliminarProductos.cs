using ApiPrueba.Dominio;

namespace ApiPrueba.Aplicacion.Productos
{
    public class EliminarProductos
    {
        private readonly IRepositorioProducto _repo;

        public EliminarProductos(IRepositorioProducto repo)
        {
            _repo = repo;
        }

        public async Task EjecutarAsync(int id)
        {
            await _repo.EliminarAsync(id);
        }
    }
}