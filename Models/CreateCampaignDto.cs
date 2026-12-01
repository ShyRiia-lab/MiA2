namespace Crowdfunding_Platform.Models
{
    public class CreateCampaignDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal TargetAmount { get; set; }
        public DateTime Deadline { get; set; }

    }
}
