using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using GastosApp.ViewModels;
using GastosApp.Repository;



namespace GastosApp.ViewModels
{
    public partial class GastosListaViewModel : ObservableObject
    {
        private readonly IGastoRepository _repo;
        public ObservableCollection<Gastos> Gastos { get; } = new();

        [ObservableProperty] private bool estaCargando;
        [ObservableProperty] private bool estaVacia;
        [ObservableProperty] private bool hayError;

        public GastosListaViewModel(IGastoRepository repo)
        {
            _repo = repo;
        }

        [RelayCommand]
        private async Task CargarAsync()
        {
            EstaCargando = true;
            HayError = false;
            try
            {
                var lista = await _repo.ObtenerTodosAsync();
                Gastos.Clear();
                foreach (var g in lista) Gastos.Add(g);
                EstaVacia = Gastos.Count == 0;
            }
            catch
            {
                HayError = true;

            }
            finally
            {
                EstaCargando = false;
            }

        }
        [RelayCommand]
        private async Task verDetalleAsync(Gastos gasto)
        {
            await Shell.Current.GoToAsync($"detalle?id={gasto.Id}");
        }
    }
}








