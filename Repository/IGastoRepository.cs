using System;
using System.Collections.Generic;
using System.Text;

namespace GastosApp.Repository
{
    public interface IGastoRepository
    {
        Task<List<Gastos>> ObtenerTodosAsync();
        Task<Gastos> ObtenerPorIdAsync(int id);
        Task<int> AgregarAsync(Gastos gasto);
        Task<int> ActualizarAsync(Gastos gasto);
        Task<int> EliminarAsync(int id);
    }
}
