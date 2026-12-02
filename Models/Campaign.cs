using System;
using System.Collections.Generic;

namespace Crowdfunding_Platform2.Models;

public class Campaign
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal TargetAmount { get; set; }
    public decimal CurrentAmount { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime Deadline { get; set; }
    public string Status { get; set; } = "Active";
    public List<RewardTier> RewardTiers { get; set; } = new();
    public List<BackerPledge> Pledges { get; set; } = new();
}