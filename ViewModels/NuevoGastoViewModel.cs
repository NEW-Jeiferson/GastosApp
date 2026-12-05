using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GastosApp.Repository;
using System.Globalization;

namespace GastosApp.ViewModels
{
    public partial class NuevoGastoViewModel : ObservableObject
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

        [RelayCommand]
        public async Task GuardarAsync()
        {
            if (string.IsNullOrWhiteSpace(descripcion))
            {
                MensajeError = "La descripción es obligatoria.";
                return;
            }

            if (string.IsNullOrWhiteSpace(categoria))
            {
                MensajeError = "La categoría es obligatoria.";
                return;
            }

            if (!decimal.TryParse(monto, NumberStyles.Number, CultureInfo.CurrentCulture, out var montoNumerico) || montoNumerico <= 0)
            {
                MensajeError = "Introduce un importe válido mayor que cero.";
                return;
            }

            MensajeError = string.Empty;

            var gasto = new Gastos
            {
                Descripcion = descripcion,
                Monto = montoNumerico,
                Categoria = categoria,
                Fecha = fecha
            };

            try
            {
                await _repo.AgregarAsync(gasto);
                await Shell.Current.GoToAsync("..");
            }
            catch 
            {
                MensajeError = "No se pudo guardar. Intenta de nuevo.";
            }
        }
    }
}
