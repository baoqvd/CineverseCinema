using System.IO;
using System.Text.Json;

namespace CinemaManageProject.Helpers;

/// <summary>
/// Lựa chọn riêng trên máy này: chế độ sáng tối và tên đăng nhập cần nhớ. Không lưu mật khẩu.
/// </summary>
public sealed class UserSettings
{
    private static readonly string DefaultPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "CinemaManageProject",
        "settings.json");

    /// <summary>Tệp lưu lựa chọn. Test đổi sang tệp tạm.</summary>
    public static string FilePath { get; set; } = DefaultPath;

    public bool IsDarkTheme { get; set; }
    public string RememberedUsername { get; set; } = string.Empty;

    public static UserSettings Load()
    {
        try
        {
            return File.Exists(FilePath)
                ? JsonSerializer.Deserialize<UserSettings>(File.ReadAllText(FilePath)) ?? new UserSettings()
                : new UserSettings();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            // Tệp hỏng thì dùng lựa chọn mặc định, không chặn người dùng vào app.
            LogHelper.Write(ex);
            return new UserSettings();
        }
    }

    public static void Update(Action<UserSettings> change)
    {
        UserSettings settings = Load();
        change(settings);
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(settings));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            LogHelper.Write(ex);
        }
    }
}
