// Program.cs - Application Entry Point
// Created by Voll
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Forza_Mods_AIO.Services;
using Forza_Mods_AIO.ViewModels;
using Forza_Mods_AIO.ViewModels.Pages;

namespace Forza_Mods_AIO;

public class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        var host = Host.CreateDefaultBuilder(args)
            .ConfigureServices((context, services) =>
            {
                // ViewModels
                services.AddSingleton<MainWindowViewModel>();
                services.AddSingleton<AioInfoViewModel>();
                services.AddSingleton<AboutViewModel>();
                services.AddSingleton<SettingsViewModel>();
                services.AddSingleton<CarViewModel>();
                services.AddSingleton<CameraViewModel>();
                services.AddSingleton<CustomizationViewModel>();
                services.AddSingleton<EnvironmentViewModel>();
                services.AddSingleton<SelfVehicleViewModel>();
                services.AddSingleton<HandlingViewModel>();
                services.AddSingleton<MiscViewModel>();
                services.AddSingleton<PhotomodeViewModel>();
                services.AddSingleton<TuningViewModel>();
                services.AddSingleton<UnlocksViewModel>();
                services.AddSingleton<AutoshowViewModel>();
                services.AddSingleton<SearchViewModel>();

                // Views
                services.AddSingleton<Views.MainWindow>();

                // Services
                services.AddSingleton<ApplicationHostService>();
                services.AddSingleton<WindowsProviderService>();

                // Hosted services
                services.AddHostedService<ApplicationHostService>();
            })
            .Build();

        var app = new App();
        app.InitializeComponent();
        app.Services = host.Services;

        host.Start();
        app.Run();
    }
}
