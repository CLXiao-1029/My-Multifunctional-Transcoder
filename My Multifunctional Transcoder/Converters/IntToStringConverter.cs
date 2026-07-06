using System.Globalization;
using System.Windows.Data;

namespace My_Multifunctional_Transcoder.Converters;

public class IntToStringConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value?.ToString() ?? "0";
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string s && int.TryParse(s, out var result))
            return result;
        return 0;
    }
}
