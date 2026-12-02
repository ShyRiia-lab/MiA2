using Crowdfunding_Platform2.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICampaignService
{
    Task<IEnumerable<CampaignResponseDto>> GetAllCampaignsAsync();
    Task<CampaignResponseDto?> GetCampaignByIdAsync(string id);
    Task<CampaignResponseDto> CreateCampaignAsync(CreateCampaignDto createDto);
    Task<bool> FundCampaignAsync(string id, decimal amount);
    Task<bool> UpdateCampaignAsync(string id, UpdateCampaignDto updateDto);
    Task<bool> DeleteCampaignAsync(string id);

    
    Task<CampaignAnalyticsDto> GetAnalyticsAsync();
    Task<CampaignResponseDto?> GetTopFundedCampaignAsync(string? statusFilter = null);
    Task<decimal> CalculateAverageFundingProgressAsync(decimal minimumTargetAmount);
}