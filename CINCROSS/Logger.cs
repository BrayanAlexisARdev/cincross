using System;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace CINCROSS;

internal static class Logger
{
    private static readonly string _logPath = Path.Combine(Path.GetTempPath(), "x5ver_debug.log");
    private static readonly string _hlsLogPath = Path.Combine(Path.GetTempPath(), "hlsplayer_log.txt");
    private static readonly object _logLock = new object();
    private static readonly object _hlsLogLock = new object();
    private const long MaxLogSize = 2 * 1024 * 1024;

    [Conditional("DEBUG")]
    public static void Debug(string message)
    {
        DebugWrite($"{DateTime.Now:HH:mm:ss.fff} [DEBUG] {message}");
    }

    public static void Error(string context, Exception ex)
    {
        var line = $"{DateTime.Now:HH:mm:ss.fff} [ERROR] {context}: {ex.GetType().Name}: {ex.Message}";
        if (!string.IsNullOrEmpty(ex.StackTrace))
            line += Environment.NewLine + ex.StackTrace;
        DebugWrite(line);
        WriteLine(_logPath, line, _logLock);
    }

    public static void Warn(string message)
    {
        DebugWrite($"{DateTime.Now:HH:mm:ss.fff} [WARN] {message}");
    }

    public static void Info(string message)
    {
        DebugWrite($"{DateTime.Now:HH:mm:ss.fff} [INFO] {message}");
    }

    public static void Hls(string message)
    {
        WriteLine(_hlsLogPath, $"{DateTime.Now:HH:mm:ss.fff} [HlsPlayer] {message}", _hlsLogLock);
    }

    public static void HlsDownloader(string message)
    {
        WriteLine(_hlsLogPath, $"{DateTime.Now:HH:mm:ss.fff} [HlsDownloader] {message}", _hlsLogLock);
    }

    private static void WriteLine(string path, string line, object sync)
    {
        try
        {
            lock (sync)
            {
                using var fs = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
                using var writer = new StreamWriter(fs, new UTF8Encoding(false));
                writer.WriteLine(line);
                writer.Flush();
                if (fs.Length > MaxLogSize)
                {
                    fs.SetLength(0);
                    fs.Position = 0;
                    fs.Write(Encoding.UTF8.GetBytes($"{DateTime.Now:HH:mm:ss.fff} [LOG] Rotated (size limit reached){Environment.NewLine}"));
                }
            }
        }
        catch
        {
        }
    }

    [Conditional("DEBUG")]
    private static void DebugWrite(string line)
    {
        System.Diagnostics.Debug.WriteLine(line);
    }
}
