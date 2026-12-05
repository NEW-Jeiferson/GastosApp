using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GastosApp.Repository;
using GastosApp.ViewModels;

namespace GastosApp.ViewModels
{
    internal class NuevoGastoViewModel : ObservableObject
    {
        private readonly IGastoRepository _repo;
        
        [ObservableProperty] private string descripcion = string.Empty;
        [ObservableProperty] private string monto = string.Empty;
        [ObservableProperty] private DateTime fecha = DateTime.Today;
        [ObservableProperty] private string categoria = string.Empty;
        [ObservableProperty] private string  mensajeError = string.Empty;
        

        public NuevoGastoViewModel(IGastoRepository repo)
        {
            _repo = repo;

        }

        public object gastosValidator { get; private set; }

        [RelayCommand]
        public async Task GuardarAsync()
        {
            mensajeError = gastosValidator.Validar(descripcion, monto, fecha);
            if (mensajeError != string.Empty) return;

            var gasto = new GastoRepository
            {
                Descripcion = descripcion,
                Monto = double.Parse(monto),
                Categoria = categoria,
                Fecha = fecha
            };

            try
            {
                await _repo.AgregarAsync(gasto);
                await Shell.Current.GoToAsync("..");
            
            
            catch 
            {
                mensajeError = "No me pudo guardar. Intenta de nuevo.";
            }
        }
    }
}
