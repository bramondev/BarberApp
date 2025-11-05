
using CommunityToolkit.Mvvm; 
using BarbeApp.Mobile.Services;
using BarbeApp.Mobile.ViewModels;
using BarbeApp.Mobile.Views;
using Microsoft.Maui.Hosting;
using System.Net.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Hosting;
using Microsoft.Maui.Controls.Hosting;
using BarbeApp.Mobile;

namespace BarbeApp.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

       
        builder.Services.AddSingleton<HttpClient>();
        builder.Services.AddSingleton<IAuthApiService, AuthApiService>();
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<RegisterViewModel>();
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<RegisterPage>();
        builder.Services.AddTransient<MainPage>(); 

#if DEBUG
       
#endif
        return builder.Build();
    }
}