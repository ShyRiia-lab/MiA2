namespace Crowdfunding_Platform2.Models
{
    public class CampaignDto
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal TargetAmount { get; set; }
        public decimal CurrentAmount { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
