using Microsoft.Extensions.Logging;
using AppProductos.Data;

namespace AppProductos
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

            
            builder.Services.AddSingleton(new AppDatabase(
                Path.Combine(FileSystem.AppDataDirectory, "appsql.db")));

#if DEBUG
            builder.Logging.AddDebug();
#endif

            
            var mauiApp = builder.Build();
            App.InitServices(mauiApp.Services);
            return mauiApp;
        }
    }
}
