using System;

namespace Crowdfunding_Platform2.Models;

public class BackerPledge
{
    public int Id { get; set; }
    public int CampaignId { get; set; }
    public int? RewardTierId { get; set; }
    public string BackerName { get; set; } = string.Empty;
    public decimal PledgeAmount { get; set; }
    public DateTime PledgedAt { get; set; } = DateTime.UtcNow;
    public PledgeStatus Status { get; set; } = PledgeStatus.Held;
}