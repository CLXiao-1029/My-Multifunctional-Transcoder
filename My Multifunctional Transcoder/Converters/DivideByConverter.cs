using System.Globalization;
using System.Windows.Data;

namespace My_Multifunctional_Transcoder.Converters;

public class DivideByConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var divisor = System.Convert.ToDouble(parameter, CultureInfo.InvariantCulture);
        var val = System.Convert.ToDouble(value, CultureInfo.InvariantCulture);
        return (val / divisor).ToString("F0", CultureInfo.InvariantCulture);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var divisor = System.Convert.ToDouble(parameter, CultureInfo.InvariantCulture);
        if (value is string s && double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var d))
            return System.Convert.ToInt64(d * divisor);
        return System.Convert.ToInt64(System.Convert.ToDouble(value, CultureInfo.InvariantCulture) * divisor);
    }
}
