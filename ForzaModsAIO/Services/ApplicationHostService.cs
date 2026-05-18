// Services - Application Host Service
// Created by Voll
using System.Windows;
using ControlzEx.Theming;
using Forza_Mods_AIO.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Forza_Mods_AIO.Services;

public class ApplicationHostService : IHostedService
{
    private readonly IServiceProvider _serviceProvider;

    public ApplicationHostService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await HandleActivationAsync();
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    private async Task HandleActivationAsync()
    {
        await Task.CompletedTask;

        if (Application.Current.Windows.OfType<MainWindow>().Any())
            return;

        InitTheme();

        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        mainWindow.Show();
        Application.Current.MainWindow = mainWindow;
    }

    private void InitTheme()
    {
        ThemeManager.Current.ChangeTheme(Application.Current, "Dark.Blue");
    }
}

public class WindowsProviderService
{
    private readonly IServiceProvider _serviceProvider;

    public WindowsProviderService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public void Show<T>() where T : Window
    {
        var window = _serviceProvider.GetRequiredService<T>();
        window.Show();
    }
}
