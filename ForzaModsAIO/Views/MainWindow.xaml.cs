// MainWindow.xaml.cs
// Created by Voll
using System.Windows;
using System.Windows.Controls;
using Forza_Mods_AIO.ViewModels;
using Forza_Mods_AIO.Views.Pages;
using MahApps.Metro.Controls;

namespace Forza_Mods_AIO.Views;

public partial class MainWindow : MetroWindow
{
    private readonly MainWindowViewModel _viewModel;

    public MainWindow()
    {
        _viewModel = new MainWindowViewModel();
        DataContext = _viewModel;
        InitializeComponent();
        NavListBox.SelectedIndex = 0;
    }

    private async void AttachButton_Click(object sender, RoutedEventArgs e)
    {
        GameStatusText.Text = "Searching for game...";
        await _viewModel.AttachToGameCommand.ExecuteAsync(null);
        GameStatusText.Text = _viewModel.GameStatus;
    }

    private void NavListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (NavListBox.SelectedItem is not ListBoxItem item) return;
        var tag = item.Tag?.ToString();

        Page page = tag switch
        {
            "AioInfo" => new AioInfoPage(),
            "SelfVehicle" => new SelfVehiclePage(),
            "Car" => new CarPage(),
            "Camera" => new CameraPage(),
            "Customization" => new CustomizationPage(),
            "Environment" => new EnvironmentPage(),
            "Handling" => new HandlingPage(),
            "Misc" => new MiscPage(),
            "Photomode" => new PhotomodePage(),
            "Tuning" => new TuningPage(),
            "Unlocks" => new UnlocksPage(),
            "Autoshow" => new AutoshowPage(),
            "Search" => new SearchPage(),
            "Settings" => new SettingsPage(),
            "About" => new AboutPage(),
            _ => new AioInfoPage()
        };

        ContentFrame.Navigate(page);
    }
}
