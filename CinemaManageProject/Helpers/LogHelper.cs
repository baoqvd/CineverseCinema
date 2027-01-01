using System.IO;

namespace CinemaManageProject.Helpers;

/// <summary>
/// Ghi lỗi ra Logs/app.log cạnh tệp chạy.
/// </summary>
public static class LogHelper
{
    public static string LogPath { get; } = Path.Combine(AppContext.BaseDirectory, "Logs", "app.log");

    public static void Write(Exception ex)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(LogPath)!);
            File.AppendAllText(LogPath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {ex}\n\n");
        }
        catch (IOException)
        {
            // Không ghi được log thì bỏ qua, tránh che mất lỗi gốc.
        }
        catch (UnauthorizedAccessException)
        {
        }
    }
}
