using GastosApp.View;

namespace GastosApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(AgregarGastoPage), typeof(AgregarGastoPage));
        }
    }
}
