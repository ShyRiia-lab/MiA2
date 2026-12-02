using AutoMapper;
using Crowdfunding_Platform2.Mappings;
using Crowdfunding_Platform2.Models;
using Crowdfunding_Platform2.Repositories;
using Crowdfunding_Platform2.Services;
using Moq;
using Xunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Crowdfunding_Platform.Tests;

public class CampaignServiceTests
{
    private readonly Mock<ICampaignRepository> _mockRepo;
    private readonly IMapper _mapper;
    private readonly CampaignService _service;

    public CampaignServiceTests()
    {
        _mockRepo = new Mock<ICampaignRepository>();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAutoMapper(cfg => cfg.AddProfile<CampaignProfile>());
        var provider = services.BuildServiceProvider();

        _mapper = provider.GetRequiredService<IMapper>();
        _service = new CampaignService(_mockRepo.Object, _mapper);
    }

    [Fact]
    public async Task GetAnalyticsAsync_WithMixedCampaigns_ReturnsAccurateAggregates()
    {
        var campaigns = new List<Campaign>
        {
            new() { Id = "1", Title = "C1", TargetAmount = 20000m, CurrentAmount = 10000m, Status = "Active" },
            new() { Id = "2", Title = "C2", TargetAmount = 40000m, CurrentAmount = 40000m, Status = "Completed" },
            new() { Id = "3", Title = "C3", TargetAmount = 30000m, CurrentAmount = 5000m, Status = "Active" }
        };
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(campaigns);

        var result = await _service.GetAnalyticsAsync();

        Assert.Equal(3, result.TotalCount);
        Assert.Equal(2, result.ActiveCount);
        Assert.Equal(1, result.CompletedCount);
        Assert.Equal(55000m, result.TotalRaisedAmount);
        Assert.Equal(30000m, result.AverageTargetAmount);
        _mockRepo.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAnalyticsAsync_EmptyCollection_ReturnsZeros()
    {
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(Array.Empty<Campaign>());

        var result = await _service.GetAnalyticsAsync();

        Assert.Equal(0, result.TotalCount);
        Assert.Equal(0m, result.TotalRaisedAmount);
        Assert.Equal(0m, result.AverageTargetAmount);
        _mockRepo.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetTopFundedCampaignAsync_FilterByActive_ReturnsHighestFundedActiveCampaign()
    {
        var campaigns = new List<Campaign>
        {
            new() { Id = "1", Title = "Low Active", CurrentAmount = 5000m, TargetAmount = 20000m, Status = "Active" },
            new() { Id = "2", Title = "Top Completed", CurrentAmount = 90000m, TargetAmount = 90000m, Status = "Completed" },
            new() { Id = "3", Title = "Top Active", CurrentAmount = 25000m, TargetAmount = 50000m, Status = "Active" }
        };
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(campaigns);

        var top = await _service.GetTopFundedCampaignAsync("Active");

        Assert.NotNull(top);
        Assert.Equal("3", top.Id);
        Assert.Equal(25000m, top.CurrentAmount);
    }

    [Fact]
    public async Task FundCampaignAsync_NonPositiveAmount_ThrowsArgumentOutOfRangeExceptionAndNeverCallsRepo()
    {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            _service.FundCampaignAsync("valid-id", 0m));

        _mockRepo.Verify(r => r.GetByIdAsync(It.IsAny<string>()), Times.Never);
        _mockRepo.Verify(r => r.ReplaceAsync(It.IsAny<string>(), It.IsAny<Campaign>()), Times.Never);
    }

    [Fact]
    public async Task FundCampaignAsync_ReachingTarget_UpdatesStatusToCompletedAndSaves()
    {
        var campaign = new Campaign
        {
            Id = "camp-1",
            Title = "Test",
            TargetAmount = 15000m,
            CurrentAmount = 10000m,
            Status = "Active"
        };
        _mockRepo.Setup(r => r.GetByIdAsync("camp-1")).ReturnsAsync(campaign);
        _mockRepo.Setup(r => r.ReplaceAsync("camp-1", It.IsAny<Campaign>())).ReturnsAsync(true);

        var success = await _service.FundCampaignAsync("camp-1", 5000m);

        Assert.True(success);
        Assert.Equal("Completed", campaign.Status);
        Assert.Equal(15000m, campaign.CurrentAmount);
        _mockRepo.Verify(r => r.ReplaceAsync("camp-1", campaign), Times.Once);
    }

    [Fact]
    public async Task CalculateAverageFundingProgressAsync_NegativeMinimum_ThrowsArgumentOutOfRangeException()
    {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            _service.CalculateAverageFundingProgressAsync(-100m));
    }
}