using System.Windows;

namespace My_Multifunctional_Transcoder.Views;

public enum DialogType { Info, Warning, Error, Question }
public enum DialogButtons { OK, YesNo, OKCancel }

public partial class MessageDialog : Window
{
    public string DialogTitle { get; }
    public string Message { get; }
    public string IconText { get; }
    public DialogButtons Buttons { get; }

    public MessageDialog(string title, string message, string icon, DialogButtons buttons, Window? owner)
    {
        DialogTitle = title;
        Message = message;
        IconText = icon;
        Buttons = buttons;
        Owner = owner;
        DataContext = this;
        InitializeComponent();
    }

    public static void ShowInfo(string message, string title = "提示", Window? owner = null)
        => Show(message, title, DialogType.Info, DialogButtons.OK, owner);

    public static void ShowWarning(string message, string title = "警告", Window? owner = null)
        => Show(message, title, DialogType.Warning, DialogButtons.OK, owner);

    public static void ShowError(string message, string title = "错误", Window? owner = null)
        => Show(message, title, DialogType.Error, DialogButtons.OK, owner);

    public static bool ShowQuestion(string message, string title = "确认", Window? owner = null)
        => Show(message, title, DialogType.Question, DialogButtons.YesNo, owner) == true;

    public static bool ShowOKCancel(string message, string title = "确认", Window? owner = null)
        => Show(message, title, DialogType.Question, DialogButtons.OKCancel, owner) == true;

    private static bool? Show(string message, string title, DialogType type, DialogButtons buttons, Window? owner)
    {
        var icons = new Dictionary<DialogType, string>
        {
            [DialogType.Info] = "ℹ",
            [DialogType.Warning] = "⚠",
            [DialogType.Error] = "✖",
            [DialogType.Question] = "❓"
        };

        var dialog = new MessageDialog(title, message, icons[type], buttons, owner ?? Application.Current.MainWindow);
        return dialog.ShowDialog();
    }

    private void OkButton_Click(object sender, RoutedEventArgs e) => DialogResult = true;
    private void CancelButton_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    private void YesButton_Click(object sender, RoutedEventArgs e) => DialogResult = true;
    private void NoButton_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
