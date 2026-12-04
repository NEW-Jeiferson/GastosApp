using GastosApp.View;
using Microsoft.Extensions.DependencyInjection;

namespace GastosApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new SplashPage());
        }
    }
}