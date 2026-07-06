using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using My_Multifunctional_Transcoder.Models;
using My_Multifunctional_Transcoder.Services;
using My_Multifunctional_Transcoder.Views;

namespace My_Multifunctional_Transcoder.ViewModels;

public partial class MainViewModel : INotifyPropertyChanged
{
    private static readonly Dictionary<string, List<string>> VideoCodecMap = new()
    {
        ["mp4"] = new() { "libx264", "libx265", "mpeg4", "copy" },
        ["mkv"] = new() { "libx264", "libx265", "libvpx-vp9", "mpeg4", "copy" },
        ["avi"] = new() { "mpeg4", "libx264", "copy" },
        ["mov"] = new() { "libx264", "libx265", "mpeg4", "copy" },
        ["webm"] = new() { "libvpx-vp9", "copy" },
    };

    private static readonly Dictionary<string, List<string>> AudioCodecMap = new()
    {
        ["mp4"] = new() { "aac", "mp3", "copy" },
        ["mkv"] = new() { "aac", "mp3", "opus", "copy" },
        ["avi"] = new() { "mp3", "aac", "copy" },
        ["mov"] = new() { "aac", "mp3", "copy" },
        ["webm"] = new() { "opus", "copy" },
    };

    private readonly FFmpegService _ffmpegService;
    private CancellationTokenSource? _cts;
    private MediaFileItem? _selectedFile;
    private TranscodePreset? _selectedPreset;
    private string? _logText;
    private bool _isProcessing;

    public ObservableCollection<MediaFileItem> Files { get; } = new();
    public ObservableCollection<TranscodePreset> Presets { get; } = new();
    public ObservableCollection<LogEntry> LogEntries { get; } = new();

    public MediaFileItem? SelectedFile
    {
        get => _selectedFile;
        set
        {
            if (_selectedFile != null)
                _selectedFile.PropertyChanged -= OnSelectedFilePropertyChanged;
            _selectedFile = value;
            if (_selectedFile != null)
                _selectedFile.PropertyChanged += OnSelectedFilePropertyChanged;
            OnPropertyChanged();
            OnPropertyChanged(nameof(AvailableVideoCodecs));
            OnPropertyChanged(nameof(AvailableAudioCodecs));
        }
    }

    public TranscodePreset? SelectedPreset
    {
        get => _selectedPreset;
        set { _selectedPreset = value; OnPropertyChanged(); }
    }

    public string? LogText
    {
        get => _logText;
        set { _logText = value; OnPropertyChanged(); }
    }

    public bool IsProcessing
    {
        get => _isProcessing;
        set { _isProcessing = value; OnPropertyChanged(); }
    }

    public List<string> AvailableVideoCodecs => SelectedFile != null
        ? VideoCodecMap.GetValueOrDefault(SelectedFile.OutputFormat, new() { "libx264", "copy" })
        : new() { "libx264" };

    public List<string> AvailableAudioCodecs => SelectedFile != null
        ? AudioCodecMap.GetValueOrDefault(SelectedFile.OutputFormat, new() { "aac", "copy" })
        : new() { "aac" };

    public ICommand AddFilesCommand { get; }
    public ICommand RemoveSelectedCommand { get; }
    public ICommand ClearCompletedCommand { get; }
    public ICommand ApplyPresetCommand { get; }
    public ICommand SavePresetCommand { get; }
    public ICommand StartAllCommand { get; }
    public ICommand StopCommand { get; }
    public ICommand OpenOutputDirCommand { get; }
    public ICommand OpenSettingsCommand { get; }
    public ICommand RetrySelectedCommand { get; }
    public ICommand BrowseOutputCommand { get; }

    public MainViewModel(FFmpegService ffmpegService)
    {
        _ffmpegService = ffmpegService;

        AddFilesCommand = new RelayCommand(_ => AddFiles());
        RemoveSelectedCommand = new RelayCommand(_ => RemoveSelected(), _ => SelectedFile != null);
        ClearCompletedCommand = new RelayCommand(_ => ClearCompleted());
        ApplyPresetCommand = new RelayCommand(_ => ApplyPreset(), _ => SelectedPreset != null && SelectedFile != null);
        SavePresetCommand = new RelayCommand(_ => SavePreset(), _ => SelectedFile != null);
        StartAllCommand = new RelayCommand(_ => StartAll(), _ => !IsProcessing && Files.Count > 0);
        StopCommand = new RelayCommand(_ => Stop(), _ => IsProcessing);
        OpenOutputDirCommand = new RelayCommand(_ => OpenOutputDir(), _ => SelectedFile != null);
        OpenSettingsCommand = new RelayCommand(_ => OpenSettings());
        RetrySelectedCommand = new RelayCommand(_ => RetrySelected(), _ => SelectedFile != null && SelectedFile.Status == MediaFileStatus.Failed);
        BrowseOutputCommand = new RelayCommand(_ => BrowseOutput(), _ => SelectedFile != null);

        Files.CollectionChanged += (_, _) => CommandManager.InvalidateRequerySuggested();
        PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(SelectedFile) || e.PropertyName == nameof(SelectedPreset) || e.PropertyName == nameof(IsProcessing))
                CommandManager.InvalidateRequerySuggested();
        };

        InitializePresets();
    }

    private void OnSelectedFilePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MediaFileItem.OutputFormat))
        {
            OnPropertyChanged(nameof(AvailableVideoCodecs));
            OnPropertyChanged(nameof(AvailableAudioCodecs));

            if (SelectedFile != null)
            {
                if (!AvailableVideoCodecs.Contains(SelectedFile.VideoCodec))
                    SelectedFile.VideoCodec = AvailableVideoCodecs.FirstOrDefault() ?? "copy";
                if (!AvailableAudioCodecs.Contains(SelectedFile.AudioCodec))
                    SelectedFile.AudioCodec = AvailableAudioCodecs.FirstOrDefault() ?? "copy";
            }
        }
    }

    private void InitializePresets()
    {
        Presets.Add(new TranscodePreset
        {
            Name = "H.264 高质量",
            OutputFormat = "mp4",
            VideoCodec = "libx264",
            AudioCodec = "aac",
            BitrateMode = "CRF",
            CRF = 18,
            ResolutionMode = "original",
            FrameRateMode = "original"
        });

        Presets.Add(new TranscodePreset
        {
            Name = "H.265 高效压缩",
            OutputFormat = "mp4",
            VideoCodec = "libx265",
            AudioCodec = "aac",
            BitrateMode = "CRF",
            CRF = 23,
            ResolutionMode = "original",
            FrameRateMode = "original"
        });

        Presets.Add(new TranscodePreset
        {
            Name = "H.264 快速压缩",
            OutputFormat = "mp4",
            VideoCodec = "libx264",
            AudioCodec = "aac",
            BitrateMode = "CRF",
            CRF = 30,
            ResolutionMode = "original",
            FrameRateMode = "original"
        });
    }

    private void AddFiles()
    {
        var dialog = new OpenFileDialog
        {
            Filter = "视频/音频文件|*.mp4;*.mkv;*.avi;*.mov;*.wmv;*.flv;*.webm;*.m4v;*.mp3;*.wav;*.flac;*.aac;*.ogg;*.wma|所有文件|*.*",
            Multiselect = true,
            Title = "选择媒体文件"
        };

        if (dialog.ShowDialog() == true)
        {
            foreach (var filePath in dialog.FileNames)
            {
                AddFile(filePath);
            }
        }
    }

    public void AddFile(string filePath)
    {
        var item = new MediaFileItem
        {
            InputPath = filePath,
            OutputFormat = "mp4",
            OutputPath = GenerateOutputPath(filePath, "mp4")
        };
        Files.Add(item);

        _ = Task.Run(async () =>
        {
            var info = await _ffmpegService.GetMediaInfoAsync(filePath);
            await Application.Current.Dispatcher.InvokeAsync(() =>
            {
                item.MediaInfo = info;
                if (info != null)
                {
                    item.OutputWidth = info.Width;
                    item.OutputHeight = info.Height;
                }
            });
        });
    }

    private void RemoveSelected()
    {
        if (SelectedFile != null)
            Files.Remove(SelectedFile);
    }

    private void ClearCompleted()
    {
        var completed = Files.Where(f => f.Status == MediaFileStatus.Completed).ToList();
        foreach (var file in completed)
            Files.Remove(file);
    }

    private void ApplyPreset()
    {
        if (SelectedPreset == null || SelectedFile == null) return;

        SelectedFile.OutputFormat = SelectedPreset.OutputFormat;
        SelectedFile.VideoCodec = SelectedPreset.VideoCodec;
        SelectedFile.AudioCodec = SelectedPreset.AudioCodec;
        SelectedFile.BitrateMode = SelectedPreset.BitrateMode;
        SelectedFile.VideoBitrate = SelectedPreset.VideoBitrate;
        SelectedFile.AudioBitrate = SelectedPreset.AudioBitrate;
        SelectedFile.CRF = SelectedPreset.CRF;
        SelectedFile.FrameRateMode = SelectedPreset.FrameRateMode;
        SelectedFile.ResolutionMode = SelectedPreset.ResolutionMode;
    }

    private void SavePreset()
    {
        if (SelectedFile == null) return;

        var preset = new TranscodePreset
        {
            Name = $"自定义 {DateTime.Now:HH:mm:ss}",
            OutputFormat = SelectedFile.OutputFormat,
            VideoCodec = SelectedFile.VideoCodec,
            AudioCodec = SelectedFile.AudioCodec,
            BitrateMode = SelectedFile.BitrateMode,
            VideoBitrate = SelectedFile.VideoBitrate,
            AudioBitrate = SelectedFile.AudioBitrate,
            CRF = SelectedFile.CRF,
            FrameRateMode = SelectedFile.FrameRateMode,
            ResolutionMode = SelectedFile.ResolutionMode
        };

        Presets.Add(preset);
        SelectedPreset = preset;
    }

    private async void StartAll()
    {
        if (IsProcessing) return;

        IsProcessing = true;
        _cts = new CancellationTokenSource();
        var ct = _cts.Token;

        var pendingFiles = Files.Where(f => f.Status == MediaFileStatus.Pending).ToList();
        int successCount = 0;
        int failCount = 0;

        AppendLog("===== 开始批量转码 =====");

        try
        {
            foreach (var file in pendingFiles)
            {
                ct.ThrowIfCancellationRequested();

                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    file.Status = MediaFileStatus.Processing;
                    file.StatusText = "转码中...";
                });

                AppendLog($"开始转码: {file.FileName}");

                var progress = new Progress<string>(line =>
                {
                    Application.Current.Dispatcher.InvokeAsync(() =>
                    {
                        AppendLog($"[{file.FileName}] {line}");
                        var parsedProgress = ParseFFmpegProgress(line, file);
                        if (parsedProgress.HasValue)
                            file.Progress = parsedProgress.Value;
                    });
                });

                try
                {
                    await _ffmpegService.TranscodeAsync(
                        file.InputPath,
                        file.OutputPath,
                        file.BuildFFmpegArguments(),
                        progress,
                        ct);

                    await Application.Current.Dispatcher.InvokeAsync(() =>
                    {
                        file.Status = MediaFileStatus.Completed;
                        file.StatusText = "完成";
                        file.Progress = 100;
                    });

                    AppendLog($"完成转码: {file.FileName}");
                    successCount++;
                }
                catch (OperationCanceledException)
                {
                    AppendLog($"取消转码: {file.FileName}");
                    break;
                }
                catch (Exception ex)
                {
                    await Application.Current.Dispatcher.InvokeAsync(() =>
                    {
                        file.Status = MediaFileStatus.Failed;
                        file.StatusText = "失败";
                        file.LastError = ex.Message;
                        file.Progress = 0;
                    });

                    AppendLog($"转码失败: {file.FileName} - {ex.Message}", isError: true);
                    failCount++;
                }
            }
        }
        catch (OperationCanceledException)
        {
            AppendLog("===== 批量转码已取消 =====");
        }

        AppendLog("===== 批量转码结束 =====");
        AppendLog($"成功: {successCount}, 失败: {failCount}");

        IsProcessing = false;
        _cts = null;

        await Application.Current.Dispatcher.InvokeAsync(() =>
        {
            if (failCount > 0)
                MessageDialog.ShowWarning($"批量转码完成。\n成功: {successCount}\n失败: {failCount}", "转码完成");
            else
                MessageDialog.ShowInfo($"批量转码完成。\n成功: {successCount}\n失败: {failCount}", "转码完成");
        });
    }

    private static int? ParseFFmpegProgress(string line, MediaFileItem file)
    {
        // FFmpeg outputs progress lines like:
        // frame=  123 fps= 30 q=28.0 size=   12345kB time=00:00:05.12 bitrate=1975.2kbits/s speed=1.28x
        var timeMatch = TimeRegex().Match(line);
        if (!timeMatch.Success) return null;

        var timeStr = timeMatch.Groups[1].Value;
        if (!TimeSpan.TryParse(timeStr, out var elapsed))
            return null;

        var duration = file.MediaInfo?.DurationSeconds ?? 0;
        if (duration <= 0) return null;

        var pct = (int)Math.Min(100, (elapsed.TotalSeconds / duration) * 100);
        return pct;
    }

    private void Stop()
    {
        _cts?.Cancel();
        AppendLog("用户取消转码...");
    }

    private void OpenOutputDir()
    {
        if (SelectedFile?.OutputPath is { } outputPath)
        {
            var dir = Path.GetDirectoryName(outputPath);
            if (dir != null && Directory.Exists(dir))
            {
                System.Diagnostics.Process.Start("explorer.exe", dir);
            }
            else
            {
                MessageDialog.ShowInfo("输出目录不存在。", "提示");
            }
        }
    }

    private void OpenSettings()
    {
        var settingsWindow = new SettingsWindow { Owner = Application.Current.MainWindow };
        if (settingsWindow.ShowDialog() == true)
        {
            var dir = Path.GetDirectoryName(settingsWindow.FfmpegPath);
            if (dir != null)
                _ffmpegService.SetCustomPath(dir);
        }
    }

    private void RetrySelected()
    {
        if (SelectedFile != null && SelectedFile.Status == MediaFileStatus.Failed)
        {
            SelectedFile.Status = MediaFileStatus.Pending;
            SelectedFile.StatusText = "等待中";
            SelectedFile.LastError = "";
            SelectedFile.Progress = 0;
        }
    }

    private void BrowseOutput()
    {
        if (SelectedFile == null) return;

        var dialog = new SaveFileDialog
        {
            Filter = $"视频文件|*.{SelectedFile.OutputFormat}|所有文件|*.*",
            FileName = Path.GetFileName(SelectedFile.OutputPath),
            InitialDirectory = Path.GetDirectoryName(SelectedFile.OutputPath),
            Title = "选择输出路径"
        };

        if (dialog.ShowDialog() == true)
        {
            SelectedFile.OutputPath = dialog.FileName;
        }
    }

    private void AppendLog(string text, bool isError = false)
    {
        var timestamp = DateTime.Now.ToString("HH:mm:ss");
        LogText += $"[{timestamp}] {text}{Environment.NewLine}";

        var isErr = isError || text.Contains("error", StringComparison.OrdinalIgnoreCase)
                            || text.Contains("failed", StringComparison.OrdinalIgnoreCase);
        LogEntries.Add(new LogEntry { Timestamp = timestamp, Message = text, IsError = isErr });
    }

    private static string GenerateOutputPath(string inputPath, string format = "mp4")
    {
        var dir = Path.GetDirectoryName(inputPath) ?? "";
        var name = Path.GetFileNameWithoutExtension(inputPath);
        return Path.Combine(dir, $"{name}_converted.{format}");
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    [GeneratedRegex(@"time=(\d{2}:\d{2}:\d{2}\.\d{2})")]
    private static partial Regex TimeRegex();
}
