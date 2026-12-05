using GastosApp.ViewModels;

namespace GastosApp
{
    public partial class MainPage : ContentPage
    {
        private readonly GastosListaViewModel _viewModel;

        public MainPage(GastosListaViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.CargarCommand.ExecuteAsync(null);
        }

        private async void OnNuevoGastoClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(View.AgregarGastoPage));
        }
    }
}
