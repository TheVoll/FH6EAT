// ViewModels - All Page ViewModels
// Created by Voll
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Forza_Mods_AIO.Models;
using Forza_Mods_AIO.Resources.Theme;

namespace Forza_Mods_AIO.ViewModels.Pages;

// ============ AIO Info ============
public partial class AioInfoViewModel : ObservableObject
{
    [RelayCommand] private void LaunchUrl(string? url) { if (url != null) Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
    [RelayCommand] private void ChangeMonet() { /* Monet theme toggle */ }
    [RelayCommand] private void ShowDebugWindow() { /* Opens debug window */ }
}

// ============ About ============
public partial class AboutViewModel : ObservableObject
{
    public string Version => "v2.5.0.0 — Built by Voll";
    [RelayCommand] private void LaunchUrl(string? url) { if (url != null) Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
}

// ============ Settings ============
public partial class SettingsViewModel : ObservableObject
{
    [ObservableProperty] private Color _themeColor = Color.FromRgb(0, 120, 215);

    [RelayCommand]
    private void ChangeTheme(string? colorHex)
    {
        if (colorHex != null)
        {
            var color = (Color)ColorConverter.ConvertFromString(colorHex);
            ThemeColor = color;
            Theming.GetInstance().ChangeColor(color);
        }
    }

    [RelayCommand] private void MonetTheme() { /* Auto-detect system accent color */ }
}

// ============ Car ============
public partial class CarViewModel : ObservableObject
{
    [ObservableProperty] private bool _isSpeedEnabled;
    [ObservableProperty] private bool _isAccelEnabled;
    [ObservableProperty] private bool _isGravityEnabled;
    [ObservableProperty] private bool _isWaypointEnabled;
    [ObservableProperty] private bool _isFreezeAiEnabled;
    [ObservableProperty] private bool _isNoWaterDragEnabled;
    [ObservableProperty] private bool _isNoClipEnabled;
    [ObservableProperty] private float _speedValue = 1.0f;
    [ObservableProperty] private float _accelValue = 1.0f;
    [ObservableProperty] private float _gravityValue = 1.0f;
}

// ============ Camera ============
public partial class CameraViewModel : ObservableObject
{
    [ObservableProperty] private bool _isLimitersEnabled;
    [ObservableProperty] private bool _isCameraEnabled;
    [ObservableProperty] private float _fovValue = 60f;
}

// ============ Customization ============
public partial class CustomizationViewModel : ObservableObject
{
    [ObservableProperty] private bool _isGlowingPaintEnabled;
    [ObservableProperty] private bool _isHeadlightColourEnabled;
    [ObservableProperty] private bool _isCleanlinessEnabled;
    [ObservableProperty] private bool _isForceLodEnabled;
    [ObservableProperty] private bool _isBackfireTimeEnabled;
    [ObservableProperty] private float _glowIntensity = 1.0f;
    [ObservableProperty] private float _headlightR = 255, _headlightG = 255, _headlightB = 255;
    [ObservableProperty] private float _cleanlinessValue = 1.0f;
    [ObservableProperty] private int _lodLevel;
}

// ============ Environment ============
public partial class EnvironmentViewModel : ObservableObject
{
    [ObservableProperty] private bool _isSunRgbEnabled;
    [ObservableProperty] private bool _isTimeEnabled;
    [ObservableProperty] private float _sunR = 255, _sunG = 200, _sunB = 150;
    [ObservableProperty] private float _timeValue = 12.0f;
}

// ============ Self/Vehicle ============
public partial class SelfVehicleViewModel : ObservableObject
{
    [ObservableProperty] private bool _isWallHackEnabled;
    [ObservableProperty] private bool _isTeleportEnabled;
    [ObservableProperty] private float _teleportX, _teleportY, _teleportZ;
}

// ============ Handling ============
public partial class HandlingViewModel : ObservableObject
{
    [ObservableProperty] private bool _isHandlingEnabled;
}

// ============ Misc ============
public partial class MiscViewModel : ObservableObject
{
    [ObservableProperty] private bool _isNameEnabled, _isPrizeScaleEnabled, _isSellFactorEnabled;
    [ObservableProperty] private bool _isSkillScoreEnabled, _isDriftScoreEnabled, _isSkillTreeEnabled;
    [ObservableProperty] private bool _isMissionTimeEnabled, _isSpeedZoneEnabled, _isTrailblazerEnabled;
    [ObservableProperty] private bool _isUnbreakableEnabled, _isRaceTimeEnabled, _isBuildCapEnabled;
    [ObservableProperty] private bool _isDangerSignEnabled, _isSpeedTrapEnabled, _isDroneHeightEnabled;
    [ObservableProperty] private string _nameValue = "";
    [ObservableProperty] private float _prizeScaleValue = 1.0f, _sellFactorValue = 1.0f;
    [ObservableProperty] private float _skillScoreValue = 1.0f, _driftScoreValue = 1.0f;
}

// ============ Photomode ============
public partial class PhotomodeViewModel : ObservableObject
{
    [ObservableProperty] private bool _isNoClipEnabled;
    [ObservableProperty] private bool _isNoHeightLimitsEnabled;
    [ObservableProperty] private bool _isIncreasedZoomEnabled;
    [ObservableProperty] private bool _isModifiersEnabled;
}

// ============ Tuning ============
public partial class TuningViewModel : ObservableObject
{
    [ObservableProperty] private ObservableCollection<TuningItem> _tuningCheatsFh5 = new();
    [ObservableProperty] private bool _areUiElementsEnabled;
    [ObservableProperty] private bool _areScanPromptUiElementsEnabled = true;
    [ObservableProperty] private bool _areScanningUiElementsVisible;

    [RelayCommand]
    private async Task Scan()
    {
        AreScanningUiElementsVisible = true;
        AreScanPromptUiElementsEnabled = false;
        // Tuning scan would go here
        await Task.Delay(1000);
        AreUiElementsEnabled = true;
        AreScanningUiElementsVisible = false;
    }
}

public class TuningItem : ObservableObject
{
    public string Name { get; set; } = "";
    public float Value { get; set; }
    public float MinValue { get; set; }
    public float MaxValue { get; set; }
}

// ============ Unlocks ============
public partial class UnlocksViewModel : ObservableObject
{
    [ObservableProperty] private bool _isXpEnabled, _isCreditsEnabled, _isSkillPointsEnabled;
    [ObservableProperty] private bool _isWheelspinsEnabled, _isAccoladesEnabled, _isKudosEnabled;
    [ObservableProperty] private bool _isForzathonEnabled, _isSeriesEnabled, _isSeasonalEnabled;
    [ObservableProperty] private int _xpValue, _creditsValue, _skillPointsValue;
    [ObservableProperty] private int _wheelspinsValue, _accoladesValue, _kudosValue;
    [ObservableProperty] private int _forzathonValue, _seriesValue, _seasonalValue;
}

// ============ Autoshow ============
public partial class AutoshowViewModel : ObservableObject
{
    [ObservableProperty] private string _sqlFh5 = "";
    [ObservableProperty] private string _sqlFh4 = "";
    [ObservableProperty] private bool _uiElementsEnabled;
    [RelayCommand] private void ExecuteSql() { /* Execute SQL query */ }
}

// ============ Search ============
public partial class SearchViewModel : ObservableObject
{
    [ObservableProperty] private ObservableCollection<SearchResult> _searchResults = new();

    [RelayCommand]
    private void Search(string? query)
    {
        if (string.IsNullOrWhiteSpace(query)) return;
        SearchResults.Clear();
        // Search through all features
    }
}
