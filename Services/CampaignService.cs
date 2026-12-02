using AutoMapper;
using Crowdfunding_Platform2.Models;
using Crowdfunding_Platform2.Repositories;

public class CampaignService : ICampaignService
{
    private readonly ICampaignRepository _campaignRepository;
    private readonly IMapper _mapper;

    public CampaignService(ICampaignRepository campaignRepository, IMapper mapper)
    {
        _campaignRepository = campaignRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CampaignResponseDto>> GetAllCampaignsAsync()
    {
        var campaigns = await _campaignRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<CampaignResponseDto>>(campaigns);
    }

    public async Task<CampaignResponseDto?> GetCampaignByIdAsync(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Ідентифікатор кампанії не може бути порожнім.", nameof(id));

        var campaign = await _campaignRepository.GetByIdAsync(id);
        return campaign is null ? null : _mapper.Map<CampaignResponseDto>(campaign);
    }

    public async Task<CampaignResponseDto> CreateCampaignAsync(CreateCampaignDto createDto)
    {
        ArgumentNullException.ThrowIfNull(createDto);

        if (createDto.TargetAmount < 10000)
            throw new ArgumentException("Фінансова мета повинна становити щонайменше 10 000 грн.", nameof(createDto.TargetAmount));

        var durationDays = (createDto.Deadline - DateTime.UtcNow).TotalDays;
        if (durationDays < 14 || durationDays > 60)
            throw new ArgumentException("Тривалість збору повинна бути від 14 до 60 календарних днів.", nameof(createDto.Deadline));

        var campaignToCreate = _mapper.Map<Campaign>(createDto);
        campaignToCreate.CurrentAmount = 0;
        campaignToCreate.Status = "PendingVerification";
        campaignToCreate.CreatedAt = DateTime.UtcNow;

        var createdCampaign = await _campaignRepository.CreateAsync(campaignToCreate);
        return _mapper.Map<CampaignResponseDto>(createdCampaign);
    }

    public async Task<bool> FundCampaignAsync(string id, decimal amount)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Ідентифікатор кампанії не може бути порожнім.", nameof(id));

        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Сума внеску має бути більшою за 0.");

        var campaign = await _campaignRepository.GetByIdAsync(id);
        if (campaign == null || campaign.Status != "Active")
            return false;

        campaign.CurrentAmount += amount;
        if (campaign.CurrentAmount >= campaign.TargetAmount)
            campaign.Status = "Completed";

        return await _campaignRepository.ReplaceAsync(campaign.Id, campaign);
    }

    public async Task<bool> UpdateCampaignAsync(string id, UpdateCampaignDto updateDto)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Ідентифікатор кампанії не може бути порожнім.", nameof(id));

        ArgumentNullException.ThrowIfNull(updateDto);

        var campaign = await _campaignRepository.GetByIdAsync(id);
        if (campaign == null)
            return false;

        return await _campaignRepository.UpdateAsync(id, updateDto);
    }

    public async Task<bool> DeleteCampaignAsync(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Ідентифікатор кампанії не може бути порожнім.", nameof(id));

        var campaign = await _campaignRepository.GetByIdAsync(id);
        if (campaign == null)
            return false;

        return await _campaignRepository.DeleteAsync(id);
    }

    public async Task<CampaignAnalyticsDto> GetAnalyticsAsync()
    {
        var campaigns = await _campaignRepository.GetAllAsync();

        if (campaigns.Count == 0)
            return new CampaignAnalyticsDto(0, 0, 0, 0m, 0m);

        var totalCount = campaigns.Count;
        var activeCount = campaigns.Count(c => c.Status == "Active");
        var completedCount = campaigns.Count(c => c.Status == "Completed");
        var totalRaised = campaigns.Sum(c => c.CurrentAmount);
        var avgTarget = campaigns.Average(c => c.TargetAmount);

        return new CampaignAnalyticsDto(totalCount, activeCount, completedCount, totalRaised, avgTarget);
    }

    public async Task<CampaignResponseDto?> GetTopFundedCampaignAsync(string? statusFilter = null)
    {
        var campaigns = await _campaignRepository.GetAllAsync();

        var filtered = string.IsNullOrWhiteSpace(statusFilter)
            ? campaigns
            : campaigns.Where(c => string.Equals(c.Status, statusFilter, StringComparison.OrdinalIgnoreCase));

        var topCampaign = filtered
            .OrderByDescending(c => c.CurrentAmount)
            .ThenBy(c => c.Deadline)
            .FirstOrDefault();

        return topCampaign is null ? null : _mapper.Map<CampaignResponseDto>(topCampaign);
    }

    public async Task<decimal> CalculateAverageFundingProgressAsync(decimal minimumTargetAmount)
    {
        if (minimumTargetAmount < 0)
            throw new ArgumentOutOfRangeException(nameof(minimumTargetAmount), "Мінімальна ціль не може бути від'ємною.");

        var campaigns = await _campaignRepository.GetAllAsync();
        var eligible = campaigns
            .Where(c => c.TargetAmount >= minimumTargetAmount && c.TargetAmount > 0)
            .ToList();

        if (eligible.Count == 0)
            return 0m;

        var averageRatio = eligible.Average(c => (c.CurrentAmount / c.TargetAmount) * 100m);
        return Math.Round(averageRatio, 2);
    }
}