namespace Crowdfunding_Platform2.Models;

public class RewardTier
{
    public int Id { get; set; }
    public int CampaignId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string BonusDescription { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int? AvailableQuantity { get; set; }
}