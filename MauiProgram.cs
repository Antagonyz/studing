using Microsoft.Extensions.Logging;
using SkiaSharp.Views.Maui.Controls.Hosting;
using studing.Services;
using studing.View;
using studing.View.Labs;
using studing.ViewModels;
using studing.ViewModels.Labs;

namespace studing
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseSkiaSharp()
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
            builder.Services.AddTransient<studing.View.Labs.Lab1Page>();
            builder.Services.AddTransient<studing.View.Labs.Lab2Page>();
            builder.Services.AddTransient<studing.View.Labs.Lab3Page>();
            builder.Services.AddTransient<studing.View.Labs.Lab4Page>();
            builder.Services.AddTransient<studing.View.Labs.LabCalculationPage>();
            builder.Services.AddSingleton<VariantGenerator>();
            builder.Services.AddSingleton<LocalDbService>();
            builder.Services.AddSingleton<ILabSessionService, LabSessionService>();

            builder.Services.AddSingleton<LocalDbService>();
            builder.Services.AddSingleton<ILabSessionService, LabSessionService>();
            builder.Services.AddSingleton<IVariantGenerator, VariantGenerator>();

            builder.Services.AddTransient<Lab1ViewModel>();
            builder.Services.AddTransient<Lab2ViewModel>();
            builder.Services.AddTransient<Lab3ViewModel>();
            builder.Services.AddTransient<Lab4ViewModel>();
            builder.Services.AddTransient<studing.ViewModels.Labs.Lab3ViewModel>();
            builder.Services.AddTransient<LabCalculationViewModel>();
            builder.Services.AddTransient<LabCalculationPage>();
            return builder.Build();
        }
    }
}
