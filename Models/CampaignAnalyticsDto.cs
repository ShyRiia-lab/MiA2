namespace Crowdfunding_Platform2.Models
{
    public record CampaignAnalyticsDto(
    int TotalCount,
    int ActiveCount,
    int CompletedCount,
    decimal TotalRaisedAmount,
    decimal AverageTargetAmount
);
}
