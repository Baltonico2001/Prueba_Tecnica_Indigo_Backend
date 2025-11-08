using System.Collections.Generic;
using ApiPrueba.Dominio;
using Microsoft.EntityFrameworkCore;

namespace ApiPrueba.Infraestructura
{
    public class ConexionBD : DbContext
    {
        public DbSet<Producto> Productos { get; set; }
        public ConexionBD(DbContextOptions<ConexionBD> options) : base(options) { }
    }

    public class RepositorioProducto : IRepositorioProducto
    {
        private readonly ConexionBD _context;
        public RepositorioProducto(ConexionBD context) => _context = context;

        public async Task<List<Producto>> ObtenerTodosAsync()
        {
            return await _context.Productos.ToListAsync();
        }

        public async Task AgregarAsync(Producto producto)
        {
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Producto producto)
        {
            _context.Productos.Update(producto);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto != null)
            {
                _context.Productos.Remove(producto);
                await _context.SaveChangesAsync();
            }
        }














    }

}
