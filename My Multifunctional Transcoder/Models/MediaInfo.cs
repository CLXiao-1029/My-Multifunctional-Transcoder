namespace My_Multifunctional_Transcoder.Models;

public class MediaInfo
{
    public string FilePath { get; set; } = "";
    public string VideoCodec { get; set; } = "";
    public string AudioCodec { get; set; } = "";
    public int Width { get; set; }
    public int Height { get; set; }
    public double FrameRate { get; set; }
    public long VideoBitRate { get; set; } // bps
    public long AudioBitRate { get; set; } // bps
    public double DurationSeconds { get; set; }
    public long FileSize { get; set; } // bytes
    public string DurationDisplay => TimeSpan.FromSeconds(DurationSeconds).ToString(@"hh\:mm\:ss");
    public string ResolutionDisplay => $"{Width}x{Height}";
    public string VideoCodecDisplay => VideoCodec;
    public string FileSizeDisplay => FileSize switch
    {
        >= 1073741824 => $"{FileSize / 1073741824.0:F2} GB",
        >= 1048576 => $"{FileSize / 1048576.0:F2} MB",
        >= 1024 => $"{FileSize / 1024.0:F2} KB",
        _ => $"{FileSize} B"
    };
}
