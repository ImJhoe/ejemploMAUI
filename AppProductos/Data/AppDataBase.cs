using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppProductos.Models;


namespace AppProductos.Data
{
    public class AppDatabase
    {
        private readonly SQLiteAsyncConnection _database;

       
        public AppDatabase(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<Producto>().Wait();
            _database.CreateTableAsync<Compra>().Wait();
            _database.CreateTableAsync<Usuario>().Wait();

        }

        public Task<int> AddProductoAsync(Producto producto)
        {
            return _database.InsertAsync(producto);
        }

        public Task<List<Producto>> GetProductosAsync()
        {
            return _database.Table<Producto>().ToListAsync();
        }

        public Task<int> DeleteProductoAsync(Producto producto)
        {
            return _database.DeleteAsync(producto);
        }

        public Task<int> UpdateProductoAsync(Producto producto)
        {
            return _database.UpdateAsync(producto);
        }

        public Task<List<Usuario>> GetUsuariosAsync()
        {
            return _database.Table<Usuario>().ToListAsync();
        }

        public Task<Usuario> GetUsuarioPorNombreAsync(string nombre)
        {
            return _database.Table<Usuario>().Where(u => u.Nombre == nombre).FirstOrDefaultAsync();
        }

        public Task<int> AddUsuarioAsync(Usuario usuario)
        {
            return _database.InsertAsync(usuario);
        }
    }
}
