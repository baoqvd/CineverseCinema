using System.Globalization;
using System.Text.RegularExpressions;
using CinemaManageProject.Models;

namespace CinemaManageProject.Helpers;

/// <summary>
/// Các hàm định dạng chuỗi hiển thị dùng chung (tiền tệ VNĐ, ngày giờ, phương thức thanh toán, trạng thái).
/// </summary>
public static partial class FormatHelper
{
    private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

    /// <summary>
    /// Định dạng số tiền sang chuẩn VNĐ (ví dụ: 120.000đ).
    /// </summary>
    public static string FormatVnd(decimal amount) => $"{amount.ToString("N0", ViCulture)}đ";

    /// <summary>
    /// Đọc số tiền người dùng gõ. Nhận cả "80000", "80.000" và "80.000đ"; không nhận số âm và số lẻ.
    /// </summary>
    public static bool TryParseVnd(string? raw, out decimal amount)
    {
        string clean = (raw ?? string.Empty).Trim().TrimEnd('đ').Trim();
        string digits = clean.Replace(".", string.Empty).Replace(",", string.Empty);
        amount = 0m;
        return digits.Length is > 0 and <= 12
            && digits.All(char.IsAsciiDigit)
            && (digits.Length == clean.Length || ThousandsPattern().IsMatch(clean))
            && decimal.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out amount);
    }

    [GeneratedRegex(@"^\d{1,3}([.,]\d{3})+$")]
    private static partial Regex ThousandsPattern();

    /// <summary>
    /// Đọc ngày người dùng gõ dạng dd/MM/yyyy và đổi sang yyyy-MM-dd để lưu. Để trống thì trả true và sql là null.
    /// </summary>
    public static bool TryParseDateInput(string? raw, out string? sql)
    {
        sql = null;
        if (string.IsNullOrWhiteSpace(raw))
        {
            return true;
        }

        if (!DateOnly.TryParseExact(raw.Trim(), ["dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd"], CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date))
        {
            return false;
        }

        sql = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        return true;
    }

    /// <summary>
    /// Định dạng điểm thưởng hội viên theo chuẩn phân tách hàng nghìn tiếng Việt.
    /// </summary>
    public static string FormatPoints(int points) => $"{points.ToString("N0", ViCulture)} điểm";

    /// <summary>Số tiền rút gọn cho cột biểu đồ hẹp: 1,3tr hoặc 800k.</summary>
    public static string FormatVndShort(decimal amount) => amount >= 1_000_000m
        ? (amount / 1_000_000m).ToString("0.#", ViCulture) + "tr"
        : amount == 0m ? "0đ" : (amount / 1_000m).ToString("0.#", ViCulture) + "k";

    public static string FormatNumber(int value) => value.ToString("N0", ViCulture);

    /// <summary>Hạng thẻ không kèm tên tiếng Anh, cho chỗ hẹp.</summary>
    public static string FormatTierShort(string? tier) => FormatTier(tier).Split(" (")[0];

    /// <summary>
    /// Dịch hạng thành viên sang nhãn hiển thị đầy đủ kèm tên tiếng Anh.
    /// </summary>
    public static string FormatTier(string? tier) => tier switch
    {
        nameof(CustomerTier.Silver) => "Hạng Bạc (Silver)",
        nameof(CustomerTier.Gold) => "Hạng Vàng (Gold)",
        nameof(CustomerTier.Platinum) => "Bạch kim (Platinum)",
        _ => "Thành viên (Member)"
    };

    /// <summary>"Thứ 5", "Chủ nhật".</summary>
    public static string FormatWeekday(DateTime date)
        => date.DayOfWeek == DayOfWeek.Sunday ? "Chủ nhật" : $"Thứ {(int)date.DayOfWeek + 1}";

    /// <summary>"14:00, Thứ 7 02/01/2027".</summary>
    public static string FormatShowMoment(string startTimeSql)
        => $"{FormatSqlDateTime(startTimeSql, "HH:mm")}, {FormatWeekday(AppClock.FromSql(startTimeSql))} {FormatSqlDateTime(startTimeSql, "dd/MM/yyyy")}";

    /// <summary>
    /// Ngày chiếu nói theo cách quen miệng: Hôm nay, Ngày mai, hoặc ngày tháng.
    /// </summary>
    public static string FormatShowDay(string startTimeSql) => (AppClock.FromSql(startTimeSql).Date - AppClock.Now().Date).Days switch
    {
        0 => "Hôm nay",
        1 => "Ngày mai",
        _ => FormatSqlDateTime(startTimeSql, "dd/MM/yyyy")
    };

    /// <summary>
    /// Chuyển chuỗi ngày giờ lưu trong SQLite sang định dạng dễ đọc.
    /// </summary>
    public static string FormatSqlDateTime(string raw, string format = "dd/MM HH:mm")
        => DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out DateTime dt)
            ? dt.ToString(format, CultureInfo.InvariantCulture)
            : raw;

    /// <summary>
    /// Dịch kênh đặt vé từ mã lưu trong DB sang nhãn tiếng Việt thống nhất.
    /// </summary>
    public static string FormatBookingChannel(string raw) => raw == nameof(BookingChannel.SelfService)
        ? "Đặt online"
        : "Tại quầy";

    /// <summary>
    /// Dịch phương thức thanh toán từ mã lưu trong DB sang tiếng Việt.
    /// </summary>
    public static string FormatPaymentMethod(string raw) => raw switch
    {
        nameof(PaymentMethod.Cash) => "Tiền mặt",
        nameof(PaymentMethod.BankTransfer) => "Chuyển khoản",
        nameof(PaymentMethod.Card) => "Thẻ",
        nameof(PaymentMethod.EWallet) => "Ví điện tử",
        _ => raw
    };

    /// <summary>
    /// Dịch trạng thái phim, suất chiếu, hóa đơn và vé sang tiếng Việt.
    /// </summary>
    public static string FormatStatusLabel(string raw) => raw switch
    {
        nameof(MovieStatus.ComingSoon) => "Sắp chiếu",
        nameof(MovieStatus.NowShowing) => "Đang chiếu",
        nameof(MovieStatus.Ended) => "Ngừng chiếu",
        nameof(ShowtimeStatus.OpenForSale) => "Đang mở bán",
        nameof(ShowtimeStatus.Scheduled) => "Đã lên lịch",
        nameof(ShowtimeStatus.Completed) => "Đã chiếu",
        nameof(OrderStatus.Paid) => "Đã thanh toán",
        nameof(OrderStatus.PartiallyRefunded) => "Hoàn một phần",
        nameof(TicketStatus.Booked) => "Chờ soát vé",
        nameof(TicketStatus.CheckedIn) => "Đã check-in",
        nameof(OrderStatus.Cancelled) => "Đã hủy",
        _ => raw
    };

    /// <summary>
    /// Dịch loại phòng chiếu từ mã lưu trong DB sang nhãn dễ đọc.
    /// </summary>
    public static string FormatRoomType(string raw) => raw switch
    {
        nameof(RoomType.Standard2D) => "2D Tiêu chuẩn",
        nameof(RoomType.Standard3D) => "3D",
        nameof(RoomType.IMAX) => "IMAX",
        nameof(RoomType.VIP) => "VIP",
        _ => raw
    };

    /// <summary>
    /// Dịch loại ghế ngồi sang nhãn tiếng Việt.
    /// </summary>
    public static string FormatSeatType(string raw) => raw switch
    {
        nameof(SeatType.Standard) => "Ghế Thường",
        nameof(SeatType.VIP) => "Ghế VIP",
        nameof(SeatType.Couple) => "Ghế Đôi",
        _ => raw
    };

    /// <summary>
    /// Dịch loại vé theo đối tượng khách.
    /// </summary>
    public static string FormatTicketType(string raw) => raw switch
    {
        nameof(TicketType.Adult) => "Người lớn",
        nameof(TicketType.Child) => "Trẻ em (dưới 16 tuổi)",
        nameof(TicketType.Senior) => "Người từ 60 tuổi",
        nameof(TicketType.Disabled) => "Khuyết tật nặng",
        nameof(TicketType.SevereDisabled) => "Khuyết tật đặc biệt nặng",
        _ => raw
    };

    /// <summary>
    /// Giải thích nhãn phân loại độ tuổi của phim.
    /// </summary>
    public static string FormatAgeRating(string rating) => rating switch
    {
        nameof(AgeRating.P) => "Mọi lứa tuổi",
        nameof(AgeRating.K) => "Dưới 13 tuổi phải đi cùng người giám hộ",
        nameof(AgeRating.T13) => "Từ đủ 13 tuổi",
        nameof(AgeRating.T16) => "Từ đủ 16 tuổi",
        nameof(AgeRating.T18) => "Từ đủ 18 tuổi",
        _ => rating
    };

    /// <summary>
    /// Dịch lý do hoàn vé.
    /// </summary>
    public static string FormatRefundReason(string raw) => raw switch
    {
        nameof(RefundReason.CustomerCancel) => "Khách tự hủy",
        nameof(RefundReason.CounterCancel) => "Hủy tại quầy",
        nameof(RefundReason.ShowtimeCancelled) => "Rạp hủy suất",
        _ => raw
    };

    /// <summary>
    /// Dịch loại ngày của bảng giá.
    /// </summary>
    public static string FormatPriceDayType(string raw) => raw switch
    {
        nameof(PriceDayType.Weekday) => "Thứ Hai đến thứ Sáu",
        nameof(PriceDayType.Weekend) => "Thứ Bảy, Chủ nhật",
        nameof(PriceDayType.Holiday) => "Ngày lễ",
        _ => raw
    };

    /// <summary>
    /// Dịch nhóm món bắp nước.
    /// </summary>
    public static string FormatProductCategory(string raw) => raw switch
    {
        nameof(ProductCategory.Combo) => "Combo",
        nameof(ProductCategory.Popcorn) => "Bắp rang",
        nameof(ProductCategory.Drink) => "Nước uống",
        nameof(ProductCategory.Snack) => "Đồ ăn vặt",
        _ => raw
    };
}
