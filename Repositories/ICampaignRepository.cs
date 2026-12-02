using Crowdfunding_Platform2.Models;

namespace Crowdfunding_Platform2.Repositories;

public interface ICampaignRepository
{
    Task<IReadOnlyList<Campaign>> GetAllAsync();
    Task<Campaign?> GetByIdAsync(string id);
    Task<Campaign> CreateAsync(Campaign campaign);
    Task<bool> ReplaceAsync(string id, Campaign campaign);
    Task<bool> UpdateAsync(string id, UpdateCampaignDto dto);
    Task<bool> DeleteAsync(string id);
}
