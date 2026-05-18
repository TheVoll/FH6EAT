// App.xaml.cs
// Created by Voll
using System.Windows;
using Forza_Mods_AIO.Resources.Keybinds;

namespace Forza_Mods_AIO;

public partial class App : Application
{
    public IServiceProvider? Services { get; set; }

    private void App_OnStartup(object sender, StartupEventArgs e)
    {
        HotkeysManager.SetupSystemHook();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        HotkeysManager.ShutdownSystemHook();
        Forza_Mods_AIO.Resources.Cheats.Clear();
        base.OnExit(e);
    }
}
