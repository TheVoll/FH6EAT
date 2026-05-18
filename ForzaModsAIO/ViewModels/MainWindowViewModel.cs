// ViewModels - Main Window ViewModel
// Created by Voll
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Forza_Mods_AIO.Models;

namespace Forza_Mods_AIO.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    [ObservableProperty] private string _title = "Forza Mods EDR by Voll";
    [ObservableProperty] private string _gameStatus = "No game detected";
    [ObservableProperty] private bool _isGameAttached;
    [ObservableProperty] private GameType _currentGameType = GameType.None;
    [ObservableProperty] private Page? _currentPage;
    [ObservableProperty] private int _selectedNavIndex;

    public string Version => "v2.5.0.0";
    public string Credits => "Created by Voll";

    public ObservableCollection<NavigationItem> NavigationItems { get; } = new()
    {
        new() { Name = "AIO Info", Icon = "ℹ️", PageTypeName = "AioInfoPage" },
        new() { Name = "Self/Vehicle", Icon = "🚗", PageTypeName = "SelfVehiclePage" },
        new() { Name = "Car", Icon = "🏎️", PageTypeName = "CarPage" },
        new() { Name = "Camera", Icon = "📷", PageTypeName = "CameraPage" },
        new() { Name = "Customization", Icon = "🎨", PageTypeName = "CustomizationPage" },
        new() { Name = "Environment", Icon = "🌍", PageTypeName = "EnvironmentPage" },
        new() { Name = "Handling", Icon = "🔧", PageTypeName = "HandlingPage" },
        new() { Name = "Misc", Icon = "⚙️", PageTypeName = "MiscPage" },
        new() { Name = "Photomode", Icon = "📸", PageTypeName = "PhotomodePage" },
        new() { Name = "Tuning", Icon = "🔩", PageTypeName = "TuningPage" },
        new() { Name = "Unlocks", Icon = "🔓", PageTypeName = "UnlocksPage" },
        new() { Name = "Autoshow", Icon = "🏪", PageTypeName = "AutoshowPage" },
        new() { Name = "Search", Icon = "🔍", PageTypeName = "SearchPage" },
        new() { Name = "Settings", Icon = "⚙️", PageTypeName = "SettingsPage" },
        new() { Name = "About", Icon = "📄", PageTypeName = "AboutPage" },
    };

    [RelayCommand]
    private async Task AttachToGame()
    {
        var mem = Resources.MemorySingleton.GetInstance();

        var result = mem.OpenProcess("ForzaHorizon6");
        if (result == Memory.Types.OpenProcessResults.Success)
        {
            CurrentGameType = GameType.Fh5;
            IsGameAttached = true;
            GameStatus = "Forza Horizon 6 - Attached";
            GameVerPlat.GetInstance().Type = GameType.Fh5;
            GameVerPlat.GetInstance().Name = "Forza Horizon 6";
            return;
        }
        // Try FH5 first
        result = mem.OpenProcess("ForzaHorizon5");
        if (result == Memory.Types.OpenProcessResults.Success)
        {
            CurrentGameType = GameType.Fh5;
            IsGameAttached = true;
            GameStatus = "Forza Horizon 5 - Attached";
            GameVerPlat.GetInstance().Type = GameType.Fh5;
            GameVerPlat.GetInstance().Name = "Forza Horizon 5";
            return;
        }

        // Try FH4
        result = mem.OpenProcess("ForzaHorizon4");
        if (result == Memory.Types.OpenProcessResults.Success)
        {
            CurrentGameType = GameType.Fh4;
            IsGameAttached = true;
            GameStatus = "Forza Horizon 4 - Attached";
            GameVerPlat.GetInstance().Type = GameType.Fh4;
            GameVerPlat.GetInstance().Name = "Forza Horizon 4";
            return;
        }

        GameStatus = "No game detected - Run the game first!";
        IsGameAttached = false;
    }

    [RelayCommand]
    private void Detach()
    {
        Resources.Cheats.Clear();
        CurrentGameType = GameType.None;
        IsGameAttached = false;
        GameStatus = "Detached";
    }
}

public class NavigationItem
{
    public string Name { get; set; } = "";
    public string Icon { get; set; } = "";
    public string PageTypeName { get; set; } = "";
}
