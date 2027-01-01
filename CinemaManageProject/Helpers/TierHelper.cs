using CinemaManageProject.Models;

namespace CinemaManageProject.Helpers;

public sealed record TierRule(string Tier, decimal MinSpent, decimal PointMultiplier, string Benefits);

/// <summary>
/// Mốc chi tiêu, hệ số tích điểm và quyền lợi của từng hạng thẻ.
/// </summary>
public static class TierHelper
{
    public static IReadOnlyList<TierRule> Rules { get; } =
    [
        new(nameof(CustomerTier.Member), 0m, 1.00m, "Tích 1 điểm cho mỗi 10.000đ"),
        new(nameof(CustomerTier.Silver), 1_000_000m, 1.10m, "Tích điểm × 1,1"),
        new(nameof(CustomerTier.Gold), 5_000_000m, 1.25m, "Tích điểm × 1,25"),
        new(nameof(CustomerTier.Platinum), 10_000_000m, 1.50m, "Tích điểm × 1,5")
    ];

    public static TierRule GetRule(string? tier) => Rules.FirstOrDefault(r => r.Tier == tier) ?? Rules[0];

    public static string ComputeTier(decimal totalSpent) => Rules.Last(r => totalSpent >= r.MinSpent).Tier;

    /// <summary>
    /// Hạng kế tiếp, hoặc null khi đã ở hạng cao nhất.
    /// </summary>
    public static TierRule? GetNextRule(string? tier)
    {
        int index = Rules.ToList().FindIndex(r => r.Tier == GetRule(tier).Tier);
        return index + 1 < Rules.Count ? Rules[index + 1] : null;
    }
}
