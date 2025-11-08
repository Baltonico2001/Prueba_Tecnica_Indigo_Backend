using Microsoft.EntityFrameworkCore;

namespace ApiPrueba.Dominio
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        [Precision(18, 2)]
        public decimal Precio { get; set; }
        public int Stock { get; set; }
    }

    public interface IRepositorioProducto
    {
        Task<List<Producto>> ObtenerTodosAsync();
        Task AgregarAsync(Producto producto);
        Task ActualizarAsync(Producto producto);
        Task EliminarAsync(int id);
    }
}