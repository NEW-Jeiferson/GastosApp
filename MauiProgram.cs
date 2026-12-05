using GastosApp.Data;
using GastosApp.Repository;
using GastosApp.View;
using GastosApp.ViewModels;
using Microsoft.Extensions.Logging;

namespace GastosApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddSingleton<IGastoRepository, GastoRepository>();
            builder.Services.AddTransient<SplashPage>();
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<AgregarGastoPage>();
            builder.Services.AddTransient<GastosListaViewModel>();
            builder.Services.AddTransient<NuevoGastoViewModel>();

            return builder.Build();
        }
    }
}

