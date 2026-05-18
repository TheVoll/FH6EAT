// Resources - Theming
// Created by Voll
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace Forza_Mods_AIO.Resources.Theme;

public class Theming : INotifyPropertyChanged
{
    private static Theming? _instance;
    public static Theming GetInstance() => _instance ??= new Theming();

    private SolidColorBrush _mainColour = new(Color.FromRgb(0, 120, 215));
    private SolidColorBrush _darkishColour = new(Color.FromRgb(0, 90, 170));
    private SolidColorBrush _darkColour = new(Color.FromRgb(0, 60, 130));
    private SolidColorBrush _darkerColour = new(Color.FromRgb(0, 30, 90));

    public SolidColorBrush MainColour
    {
        get => _mainColour;
        set => SetField(ref _mainColour, value);
    }

    public SolidColorBrush DarkishColour
    {
        get => _darkishColour;
        set => SetField(ref _darkishColour, value);
    }

    public SolidColorBrush DarkColour
    {
        get => _darkColour;
        set => SetField(ref _darkColour, value);
    }

    public SolidColorBrush DarkerColour
    {
        get => _darkerColour;
        set => SetField(ref _darkerColour, value);
    }

    public Color MainColourAsColour => _mainColour.Color;

    public void ChangeColor(Color color)
    {
        MainColour = new SolidColorBrush(color);

        var hsl = RgbToHsl(color);
        DarkishColour = new SolidColorBrush(HslToRgb(hsl.h, hsl.s, Math.Max(0, hsl.l - 0.1)));
        DarkColour = new SolidColorBrush(HslToRgb(hsl.h, hsl.s, Math.Max(0, hsl.l - 0.2)));
        DarkerColour = new SolidColorBrush(HslToRgb(hsl.h, hsl.s, Math.Max(0, hsl.l - 0.3)));
    }

    private static (double h, double s, double l) RgbToHsl(Color c)
    {
        double r = c.R / 255.0, g = c.G / 255.0, b = c.B / 255.0;
        double max = Math.Max(r, Math.Max(g, b));
        double min = Math.Min(r, Math.Min(g, b));
        double h = 0, s, l = (max + min) / 2;

        if (Math.Abs(max - min) < 0.001)
        {
            h = s = 0;
        }
        else
        {
            double d = max - min;
            s = l > 0.5 ? d / (2 - max - min) : d / (max + min);
            if (Math.Abs(max - r) < 0.001) h = (g - b) / d + (g < b ? 6 : 0);
            else if (Math.Abs(max - g) < 0.001) h = (b - r) / d + 2;
            else if (Math.Abs(max - b) < 0.001) h = (r - g) / d + 4;
            h /= 6;
        }

        return (h, s, l);
    }

    private static Color HslToRgb(double h, double s, double l)
    {
        double r, g, b;
        if (Math.Abs(s) < 0.001)
        {
            r = g = b = l;
        }
        else
        {
            double q = l < 0.5 ? l * (1 + s) : l + s - l * s;
            double p = 2 * l - q;
            r = HueToRgb(p, q, h + 1.0 / 3.0);
            g = HueToRgb(p, q, h);
            b = HueToRgb(p, q, h - 1.0 / 3.0);
        }

        return Color.FromRgb((byte)(r * 255), (byte)(g * 255), (byte)(b * 255));
    }

    private static double HueToRgb(double p, double q, double t)
    {
        if (t < 0) t += 1;
        if (t > 1) t -= 1;
        if (t < 1.0 / 6.0) return p + (q - p) * 6 * t;
        if (t < 1.0 / 2.0) return q;
        if (t < 2.0 / 3.0) return p + (q - p) * (2.0 / 3.0 - t) * 6;
        return p;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(name);
        return true;
    }
}
