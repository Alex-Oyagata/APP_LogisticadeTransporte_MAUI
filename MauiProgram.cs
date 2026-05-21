using APP_LogisticadeTransporte_MAUI.Services;
using APP_LogisticadeTransporte_MAUI.ViewModels;
using APP_LogisticadeTransporte_MAUI.Views;
using Microsoft.Extensions.Logging;

namespace APP_LogisticadeTransporte_MAUI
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

            // Services
            builder.Services.AddSingleton<DatabaseService>();

            // ViewModels
            builder.Services.AddTransient<ViajesViewModel>();
            builder.Services.AddTransient<ViajeDetailViewModel>();
            builder.Services.AddTransient<ViajeEditViewModel>();
            builder.Services.AddTransient<ParadaEditViewModel>();

            // Views
            builder.Services.AddTransient<ViajesPage>();
            builder.Services.AddTransient<ViajeDetailPage>();
            builder.Services.AddTransient<ViajeEditPage>();
            builder.Services.AddTransient<ParadaEditPage>();

            return builder.Build();
        }
    }
}
