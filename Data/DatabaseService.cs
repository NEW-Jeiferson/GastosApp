using SQLite;
using Models;
using Microsoft.Maui.Storage;

namespace GastosApp.Data
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _conexion;
        
        public async Task<SQLiteAsyncConnection> AbrirAsync()
        {
            if (_conexion is not null) return _conexion;

            var ruta = Path.Combine(FileSystem.AppDataDirectory, "gastos.db3");

            var nueva = new SQLiteAsyncConnection(ruta);
            await nueva.CreateTableAsync<Gastos>();

            _conexion = nueva;
            return _conexion;
        }
    }
}
