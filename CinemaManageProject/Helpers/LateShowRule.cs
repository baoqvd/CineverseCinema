using CinemaManageProject.Models;

namespace CinemaManageProject.Helpers;

/// <summary>
/// Giới hạn tuổi của suất khuya theo Nghị định 131/2022/NĐ-CP, Điều 9 khoản 4:
/// phim cho trẻ dưới 13 tuổi phải kết thúc trước 22 giờ, cho trẻ dưới 16 tuổi trước 23 giờ.
/// </summary>
public static class LateShowRule
{
    /// <summary>
    /// Tuổi thấp nhất được xem suất này do giờ chiếu, hoặc null khi giờ chiếu không siết thêm so với nhãn phim.
    /// </summary>
    public static int? GetMinimumAge(string ageRating, DateTime start, int durationMinutes)
    {
        if (ageRating is nameof(AgeRating.T16) or nameof(AgeRating.T18))
        {
            return null;
        }

        // Suất từ 0 giờ đến trước 6 giờ sáng tính là suất khuya của ngày hôm trước.
        DateTime showDay = start.Hour < 6 ? start.Date.AddDays(-1) : start.Date;
        DateTime filmEnd = start.AddMinutes(durationMinutes);
        if (filmEnd >= showDay.AddHours(23))
        {
            return 16;
        }

        return filmEnd >= showDay.AddHours(22) && ageRating != nameof(AgeRating.T13) ? 13 : null;
    }

    /// <summary>
    /// Câu nhắc cho nhân viên và khách, hoặc null khi suất không bị giới hạn.
    /// </summary>
    public static string? Describe(string ageRating, DateTime start, int durationMinutes)
        => GetMinimumAge(ageRating, start, durationMinutes) is { } minimumAge
            ? $"Phim kết thúc lúc {start.AddMinutes(durationMinutes):HH:mm} nên không bán vé suất này cho khách dưới {minimumAge} tuổi."
            : null;
}
