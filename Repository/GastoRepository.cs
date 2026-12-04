using System;
using System.Collections.Generic;
using System.Text;
using GastosApp.Models;

namespace GastosApp.Repository
{
    public class GastoRepository : IGastoRepository
    {
        public class GastoRepository : IGastoRepository
        {
            private readonly DatabaseService _database; 
            

            public GastoRepository(DatabaseService database)
            {
                _database = database;
            }

            // Consultar todos 
            public async Task<List<Gastos>> ObtenerTodosAsync()
            {
                var db = await _database.ObtenerConexionAsync();
                return await db.Table<Gastos>()
                               .OrderByDescending(g => g.Fecha)
                               .ToListAsync();
            }

            // Consultar uno 
            public async Task<Gastos> ObtenerPorIdAsync(int id)
            {
                var db = await _database.ObtenerConexionAsync();
                return await db.FindAsync<Gastos>(id);
            }

            // Guardar uno nuevo
            public async Task<int> AgregarAsync(Gastos gasto)
            {
                var db = await _database.ObtenerConexionAsync();
                return await db.InsertAsync(gasto);
            }

            // Actualizar uno existente
            public async Task<int> ActualizarAsync(Gastos gasto)
            {
                var db = await _database.ObtenerConexionAsync();
                return await db.UpdateAsync(gasto);
            }

            // Eliminar por Id
            public async Task<int> EliminarAsync(int id)
            {
                var db = await _database.ObtenerConexionAsync();
                return await db.DeleteAsync<Gastos>(id);
            }
        }
    }
}
