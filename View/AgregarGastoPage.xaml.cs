using GastosApp.ViewModels;

namespace GastosApp.View;

public partial class AgregarGastoPage : ContentPage
{
    public AgregarGastoPage(NuevoGastoViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private async void OnCancelarClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
