namespace My_Multifunctional_Transcoder.Models;

public class TranscodePreset
{
    public string Name { get; set; } = "";
    public string OutputFormat { get; set; } = "mp4";
    public string VideoCodec { get; set; } = "libx264";
    public string AudioCodec { get; set; } = "aac";
    public string BitrateMode { get; set; } = "CRF";
    public long VideoBitrate { get; set; } = 2000000;
    public string AudioBitrate { get; set; } = "128";
    public int CRF { get; set; } = 23;
    public string FrameRateMode { get; set; } = "original";
    public string ResolutionMode { get; set; } = "original";

    public override string ToString() => Name;
}
