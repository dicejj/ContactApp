using Microsoft.Extensions.Logging;
using ContactApp.Views;
using ContactApp.ViewModels;

namespace ContactApp;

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

        // 1. Register ViewModels
        builder.Services.AddSingleton<ContactsViewModel>();
        builder.Services.AddTransient<AddContactViewModel>();
        builder.Services.AddTransient<ContactDetailsViewModel>();

        // 2. Register Views
        builder.Services.AddSingleton<AddContactPage>();
        builder.Services.AddTransient<ContactsPage>();
        builder.Services.AddTransient<ContactDetailsPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}