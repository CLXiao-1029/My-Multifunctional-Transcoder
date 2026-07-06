using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace My_Multifunctional_Transcoder.Models;

public enum MediaFileStatus { Pending, Processing, Completed, Failed }

public class MediaFileItem : INotifyPropertyChanged
{
    private string _inputPath = "";
    private string _outputPath = "";
    private int _progress;
    private string _statusText = "等待中";
    private MediaFileStatus _status = MediaFileStatus.Pending;
    private string _outputFormat = "mp4";
    private string _videoCodec = "libx264";
    private string _audioCodec = "aac";
    private int _outputWidth, _outputHeight;
    private long _videoBitrate = 2000000;
    private string _audioBitrate = "128";
    private int _crf = 23;
    private string _bitrateMode = "CRF";
    private double _frameRate;
    private string _frameRateMode = "original";
    private string _resolutionMode = "original";
    private string _lastError = "";

    public MediaInfo? MediaInfo { get; set; }

    public string InputPath
    {
        get => _inputPath;
        set { _inputPath = value; OnPropertyChanged(); OnPropertyChanged(nameof(FileName)); }
    }

    public string OutputPath
    {
        get => _outputPath;
        set { _outputPath = value; OnPropertyChanged(); }
    }

    public int Progress
    {
        get => _progress;
        set { _progress = value; OnPropertyChanged(); OnPropertyChanged(nameof(ProgressDisplay)); }
    }

    public string StatusText
    {
        get => _statusText;
        set { _statusText = value; OnPropertyChanged(); }
    }

    public MediaFileStatus Status
    {
        get => _status;
        set { _status = value; OnPropertyChanged(); OnPropertyChanged(nameof(ProgressDisplay)); }
    }

    public string OutputFormat
    {
        get => _outputFormat;
        set
        {
            if (_outputFormat != value)
            {
                _outputFormat = value;
                OnPropertyChanged();
                UpdateOutputExtension();
            }
        }
    }

    public string OutputFileName => Path.GetFileName(OutputPath);

    public void UpdateOutputExtension()
    {
        var dir = Path.GetDirectoryName(OutputPath) ?? "";
        var name = Path.GetFileNameWithoutExtension(OutputPath);
        OutputPath = Path.Combine(dir, $"{name}.{OutputFormat}");
    }

    public string VideoCodec
    {
        get => _videoCodec;
        set { _videoCodec = value; OnPropertyChanged(); }
    }

    public string AudioCodec
    {
        get => _audioCodec;
        set { _audioCodec = value; OnPropertyChanged(); }
    }

    public int OutputWidth
    {
        get => _outputWidth;
        set { _outputWidth = value; OnPropertyChanged(); }
    }

    public int OutputHeight
    {
        get => _outputHeight;
        set { _outputHeight = value; OnPropertyChanged(); }
    }

    public long VideoBitrate
    {
        get => _videoBitrate;
        set { _videoBitrate = value; OnPropertyChanged(); }
    }

    public string AudioBitrate
    {
        get => _audioBitrate;
        set { _audioBitrate = value; OnPropertyChanged(); }
    }

    public int CRF
    {
        get => _crf;
        set { _crf = value; OnPropertyChanged(); }
    }

    public string BitrateMode
    {
        get => _bitrateMode;
        set { _bitrateMode = value; OnPropertyChanged(); }
    }

    public double FrameRate
    {
        get => _frameRate;
        set { _frameRate = value; OnPropertyChanged(); }
    }

    public string FrameRateMode
    {
        get => _frameRateMode;
        set { _frameRateMode = value; OnPropertyChanged(); }
    }

    public string ResolutionMode
    {
        get => _resolutionMode;
        set { _resolutionMode = value; OnPropertyChanged(); }
    }

    public string LastError
    {
        get => _lastError;
        set { _lastError = value; OnPropertyChanged(); }
    }

    public string ProgressDisplay => Status == MediaFileStatus.Processing ? $"{Progress}%" : "";
    public string FileName => Path.GetFileName(InputPath);

    public string BuildFFmpegArguments()
    {
        var args = new StringBuilder();
        args.Append($"-c:v {VideoCodec} -c:a {AudioCodec}");
        if (ResolutionMode != "original")
            args.Append($" -s {OutputWidth}x{OutputHeight}");
        if (BitrateMode == "CRF")
            args.Append($" -crf {CRF}");
        else
            args.Append($" -b:v {VideoBitrate}");
        args.Append($" -b:a {AudioBitrate}k");
        if (FrameRateMode != "original" && FrameRate > 0)
            args.Append($" -r {FrameRate}");
        return args.ToString();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
