namespace Crowdfunding_Platform.Models
{
    public record CampaignAnalyticsDto(
    int TotalCount,
    int ActiveCount,
    int CompletedCount,
    decimal TotalRaisedAmount,
    decimal AverageTargetAmount
);
}
