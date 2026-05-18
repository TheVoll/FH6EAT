// Converters - WPF Value Converters
// Created by Voll
using System.Globalization;
using System.Windows.Data;

namespace Forza_Mods_AIO.Converters;

public class BoolParamConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool b && parameter is string s && bool.TryParse(s, out var p))
            return b == p;
        return false;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool b && b && parameter is string s && bool.TryParse(s, out var p))
            return p;
        return false;
    }
}

public class IntParamConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is int i && parameter is string s && int.TryParse(s, out var p))
            return i == p;
        return false;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool b && b && parameter is string s && int.TryParse(s, out var p))
            return p;
        return 0;
    }
}

public class MultiplyConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is double d && parameter is string s && double.TryParse(s, out var factor))
            return d * factor;
        return value;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is double d && parameter is string s && double.TryParse(s, out var factor) && factor != 0)
            return d / factor;
        return value;
    }
}

public class InstanceEqualsConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return ReferenceEquals(value, parameter);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value is true ? parameter : Binding.DoNothing;
    }
}

public class TypeToInstanceConverter : IValueConverter
{
    public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is Type type)
            return Activator.CreateInstance(type);
        return null;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value?.GetType() ?? typeof(object);
    }
}
