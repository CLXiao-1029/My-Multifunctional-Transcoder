using System.Windows;
using My_Multifunctional_Transcoder.Services;
using My_Multifunctional_Transcoder.ViewModels;

namespace My_Multifunctional_Transcoder
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static FFmpegService FFmpegService { get; } = new FFmpegService();
        public static MainViewModel MainViewModel { get; } = new MainViewModel(FFmpegService);

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            MainWindow = new MainWindow();
            MainWindow.Show();

            if (!FFmpegService.IsFFmpegAvailable())
            {
                if (Views.MessageDialog.ShowQuestion("未检测到 FFmpeg，是否现在设置路径？", "FFmpeg 未找到"))
                {
                    var settingsWindow = new Views.SettingsWindow { Owner = MainWindow };
                    if (settingsWindow.ShowDialog() == true)
                    {
                        var dir = System.IO.Path.GetDirectoryName(settingsWindow.FfmpegPath);
                        if (dir != null)
                            FFmpegService.SetCustomPath(dir);
                    }
                }
            }
        }
    }

}
