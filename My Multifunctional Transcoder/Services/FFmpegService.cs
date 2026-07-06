using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.Json;
using My_Multifunctional_Transcoder.Models;
using My_Multifunctional_Transcoder.Properties;

namespace My_Multifunctional_Transcoder.Services;

public class FFmpegService
{
    private string _ffmpegDir;

    public FFmpegService(string? ffmpegPath = null)
    {
        if (ffmpegPath != null)
        {
            _ffmpegDir = ffmpegPath;
        }
        else
        {
            _ffmpegDir = FindFFmpegPath();
        }
    }

    public string FindFFmpegPath()
    {
        // First check saved path from settings
        try
        {
            var savedPath = Settings.Default.FFmpegPath;
            if (!string.IsNullOrEmpty(savedPath))
            {
                var ffmpegExe = Path.Combine(savedPath, "ffmpeg.exe");
                if (File.Exists(ffmpegExe))
                    return savedPath;
            }
        }
        catch
        {
            // Settings infrastructure may not be available (e.g., first run or corrupt config)
        }

        // Try "where ffmpeg" to find in PATH
        try
        {
            using var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "where",
                    Arguments = "ffmpeg",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };
            process.Start();
            var output = process.StandardOutput.ReadToEnd().Trim();
            process.WaitForExit(3000);

            if (process.ExitCode == 0 && !string.IsNullOrEmpty(output))
            {
                var firstLine = output.Split(Environment.NewLine)[0].Trim();
                var dir = Path.GetDirectoryName(firstLine);
                if (dir != null && File.Exists(Path.Combine(dir, "ffmpeg.exe")))
                    return dir;
            }
        }
        catch
        {
            // Ignore errors when trying to locate ffmpeg
        }

        // Try common installation paths
        var commonPaths = new[]
        {
            @"C:\ffmpeg\bin",
            @"C:\Program Files\ffmpeg\bin",
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ffmpeg", "bin")
        };

        foreach (var path in commonPaths)
        {
            if (File.Exists(Path.Combine(path, "ffmpeg.exe")))
                return path;
        }

        // Default to current directory
        return Environment.CurrentDirectory;
    }

    public bool IsFFmpegAvailable()
    {
        return File.Exists(Path.Combine(_ffmpegDir, "ffmpeg.exe"));
    }

    public void SetCustomPath(string path)
    {
        try
        {
            Settings.Default.FFmpegPath = path;
            Settings.Default.Save();
        }
        catch
        {
            // Settings infrastructure may not be available
        }
        _ffmpegDir = path;
    }

    public async Task<MediaInfo?> GetMediaInfoAsync(string filePath)
    {
        var ffprobePath = Path.Combine(_ffmpegDir, "ffprobe.exe");

        using var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = ffprobePath,
                Arguments = $"-v quiet -print_format json -show_format -show_streams \"{filePath}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            }
        };

        process.Start();
        var output = await process.StandardOutput.ReadToEndAsync();
        await process.WaitForExitAsync();

        if (process.ExitCode != 0)
            return null;

        return ParseFFprobeOutput(output, filePath);
    }

    public async Task TranscodeAsync(
        string inputPath,
        string outputPath,
        string arguments,
        IProgress<string>? progress,
        CancellationToken ct)
    {
        var ffmpegPath = Path.Combine(_ffmpegDir, "ffmpeg.exe");

        using var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = ffmpegPath,
                Arguments = $"-y -i \"{inputPath}\" {arguments} \"{outputPath}\"",
                RedirectStandardError = true,
                RedirectStandardOutput = false,
                UseShellExecute = false,
                CreateNoWindow = true
            }
        };

        var stderrLines = new List<string>();
        const int maxStderrLines = 50;

        process.Start();

        try
        {
            while (true)
            {
                ct.ThrowIfCancellationRequested();

                var line = await process.StandardError.ReadLineAsync(ct).ConfigureAwait(false);

                if (line == null)
                    break;

                stderrLines.Add(line);
                if (stderrLines.Count > maxStderrLines)
                    stderrLines.RemoveAt(0);

                progress?.Report(line);
            }

            await process.WaitForExitAsync(ct).ConfigureAwait(false);

            if (process.ExitCode != 0)
            {
                var lastLines = stderrLines.Count > 10
                    ? stderrLines.Skip(stderrLines.Count - 10)
                    : stderrLines;
                var errorDetail = string.Join(Environment.NewLine, lastLines);
                throw new InvalidOperationException(
                    $"FFmpeg exited with code {process.ExitCode}.{Environment.NewLine}Last stderr lines:{Environment.NewLine}{errorDetail}");
            }
        }
        catch (OperationCanceledException)
        {
            try
            {
                if (!process.HasExited)
                    process.Kill(entireProcessTree: true);
            }
            catch
            {
                // Best effort
            }
            throw;
        }
    }

    private static MediaInfo ParseFFprobeOutput(string json, string filePath)
    {
        var info = new MediaInfo { FilePath = filePath };

        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        // Parse format section
        if (root.TryGetProperty("format", out var format))
        {
            if (format.TryGetProperty("duration", out var duration) && duration.ValueKind == JsonValueKind.String)
            {
                if (double.TryParse(duration.GetString(), out var dur))
                    info.DurationSeconds = dur;
            }

            if (format.TryGetProperty("size", out var size) && size.ValueKind == JsonValueKind.String)
            {
                if (long.TryParse(size.GetString(), out var sz))
                    info.FileSize = sz;
            }
        }

        // Parse streams
        if (root.TryGetProperty("streams", out var streams))
        {
            foreach (var stream in streams.EnumerateArray())
            {
                if (!stream.TryGetProperty("codec_type", out var codecType))
                    continue;

                var type = codecType.GetString();

                if (type == "video")
                {
                    if (stream.TryGetProperty("codec_name", out var codecName))
                        info.VideoCodec = codecName.GetString() ?? "";

                    if (stream.TryGetProperty("width", out var width) && width.TryGetInt32(out var w))
                        info.Width = w;

                    if (stream.TryGetProperty("height", out var height) && height.TryGetInt32(out var h))
                        info.Height = h;

                    if (stream.TryGetProperty("r_frame_rate", out var frameRate) && frameRate.ValueKind == JsonValueKind.String)
                    {
                        var frStr = frameRate.GetString();
                        if (frStr != null && frStr.Contains('/'))
                        {
                            var parts = frStr.Split('/');
                            if (parts.Length == 2 && double.TryParse(parts[0], out var num) && double.TryParse(parts[1], out var den) && den != 0)
                                info.FrameRate = num / den;
                        }
                        else if (frStr != null && double.TryParse(frStr, out var fr))
                        {
                            info.FrameRate = fr;
                        }
                    }

                    if (stream.TryGetProperty("bit_rate", out var videoBitRate) && videoBitRate.ValueKind == JsonValueKind.String)
                    {
                        if (long.TryParse(videoBitRate.GetString(), out var vbr))
                            info.VideoBitRate = vbr;
                    }
                }
                else if (type == "audio")
                {
                    if (stream.TryGetProperty("codec_name", out var audioCodecName))
                        info.AudioCodec = audioCodecName.GetString() ?? "";

                    if (stream.TryGetProperty("bit_rate", out var audioBitRate) && audioBitRate.ValueKind == JsonValueKind.String)
                    {
                        if (long.TryParse(audioBitRate.GetString(), out var abr))
                            info.AudioBitRate = abr;
                    }
                }
            }
        }

        return info;
    }
}
