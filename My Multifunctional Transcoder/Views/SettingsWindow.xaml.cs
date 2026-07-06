using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using Microsoft.Win32;

namespace My_Multifunctional_Transcoder.Views
{
    public partial class SettingsWindow : Window, INotifyPropertyChanged
    {
        private string _ffmpegPath = string.Empty;
        private string _detectionStatus = string.Empty;
        private SolidColorBrush _detectionForeground = new SolidColorBrush(Color.FromRgb(200, 0, 0));

        public event PropertyChangedEventHandler? PropertyChanged;

        public string FfmpegPath
        {
            get => _ffmpegPath;
            set
            {
                _ffmpegPath = value;
                OnPropertyChanged();
            }
        }

        public string DetectionStatus
        {
            get => _detectionStatus;
            set
            {
                _detectionStatus = value;
                DetectionForeground = value.Contains("已检测到")
                    ? new SolidColorBrush(Color.FromRgb(0, 128, 0))
                    : new SolidColorBrush(Color.FromRgb(200, 0, 0));
                OnPropertyChanged();
            }
        }

        public SolidColorBrush DetectionForeground
        {
            get => _detectionForeground;
            set
            {
                _detectionForeground = value;
                OnPropertyChanged();
            }
        }

        public SettingsWindow()
        {
            InitializeComponent();
            AutoDetectFfmpeg();
        }

        private void AutoDetectFfmpeg()
        {
            DetectionStatus = "未检测到 FFmpeg，请手动设置路径";

            // Try to find ffmpeg via "where" command
            try
            {
                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "where",
                        Arguments = "ffmpeg",
                        RedirectStandardOutput = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    }
                };
                process.Start();
                string output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();

                if (process.ExitCode == 0 && !string.IsNullOrWhiteSpace(output))
                {
                    string path = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0].Trim();
                    if (File.Exists(path))
                    {
                        FfmpegPath = path;
                        DetectionStatus = "已检测到 FFmpeg";
                        return;
                    }
                }
            }
            catch
            {
                // where command failed, continue to check settings
            }

            // Fallback: check saved settings
            try
            {
                string savedDir = Properties.Settings.Default.FFmpegPath;
                if (!string.IsNullOrEmpty(savedDir))
                {
                    // Settings stores the directory, check for ffmpeg.exe inside
                    var exePath = Path.Combine(savedDir, "ffmpeg.exe");
                    if (File.Exists(exePath))
                    {
                        FfmpegPath = exePath;
                        DetectionStatus = "已检测到 FFmpeg";
                    }
                }
            }
            catch
            {
                // Settings not available
            }
        }

        private void BrowseButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "ffmpeg.exe|ffmpeg.exe|All Files|*.*",
                Title = "选择 FFmpeg 可执行文件"
            };

            if (dialog.ShowDialog() == true)
            {
                FfmpegPath = dialog.FileName;
                DetectionStatus = File.Exists(dialog.FileName)
                    ? "已检测到 FFmpeg"
                    : "未检测到 FFmpeg，请手动设置路径";
            }
        }

        private void DownloadButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://ffmpeg.org/download.html",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"无法打开下载页面: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dir = Path.GetDirectoryName(FfmpegPath);
                if (dir != null)
                {
                    Properties.Settings.Default.FFmpegPath = dir;
                    Properties.Settings.Default.Save();
                }
            }
            catch
            {
                // Settings infrastructure may not be available
            }
            DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
