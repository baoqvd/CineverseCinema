using System.Globalization;

namespace CinemaManageProject.Helpers;

/// <summary>
/// Nguồn giờ hiện tại cho mọi luật nghiệp vụ về thời gian.
/// </summary>
public static class AppClock
{
    /// <summary>
    /// Mặc định là giờ của máy. Test gán hàm khác để giả lập giờ.
    /// </summary>
    public static Func<DateTime> Now { get; set; } = () => DateTime.Now;

    /// <summary>
    /// Giờ hiện tại dạng yyyy-MM-dd HH:mm:ss, cùng dạng với các cột thời gian trong SQLite nên so sánh chuỗi được.
    /// </summary>
    public static string NowSql => ToSql(Now());

    public static string ToSql(DateTime value) => value.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

    public static DateTime FromSql(string value) => DateTime.Parse(value, CultureInfo.InvariantCulture);
}
