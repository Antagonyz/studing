using Microsoft.Extensions.Logging;
using studing.Services;
using studing.View;
using studing.ViewModels;

namespace studing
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
            builder.Services.AddSingleton<LocalDbService>();
            builder.Services.AddTransient<MainViewModel>();
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<AdminViewModel>();
            builder.Services.AddTransient<AdminPage>();
            builder.Services.AddTransient<StudentViewModel>();
            builder.Services.AddTransient<studing.View.MenuPage1>();

            return builder.Build();
        }
    }
}
