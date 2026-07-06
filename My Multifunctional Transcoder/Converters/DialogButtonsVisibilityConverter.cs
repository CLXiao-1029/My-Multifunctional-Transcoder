using System.Globalization;
using System.Windows;
using System.Windows.Data;
using My_Multifunctional_Transcoder.Views;

namespace My_Multifunctional_Transcoder.Converters;

public class DialogButtonsVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is DialogButtons buttons && parameter is string buttonType)
        {
            return buttonType switch
            {
                "OK" => (buttons == DialogButtons.OK || buttons == DialogButtons.OKCancel) ? Visibility.Visible : Visibility.Collapsed,
                "Cancel" => (buttons == DialogButtons.OKCancel) ? Visibility.Visible : Visibility.Collapsed,
                "Yes" => (buttons == DialogButtons.YesNo) ? Visibility.Visible : Visibility.Collapsed,
                "No" => (buttons == DialogButtons.YesNo) ? Visibility.Visible : Visibility.Collapsed,
                _ => Visibility.Collapsed
            };
        }
        return Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
