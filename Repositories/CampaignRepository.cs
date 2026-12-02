using AutoMapper;
using Crowdfunding_Platform2.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Crowdfunding_Platform2.Repositories;

public class CampaignRepository : ICampaignRepository
{
    private readonly IMongoCollection<CampaignDocument> _collection;
    private readonly IMapper _mapper;

    public CampaignRepository(
        IMongoClient mongoClient,
        IOptions<MongoDbSettings> mongoSettings,
        IMapper mapper)
    {
        var database = mongoClient.GetDatabase(mongoSettings.Value.DatabaseName);
        _collection = database.GetCollection<CampaignDocument>("campaigns");
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<Campaign>> GetAllAsync()
    {
        var documents = await _collection.Find(_ => true).ToListAsync();
        return _mapper.Map<IReadOnlyList<Campaign>>(documents);
    }

    public async Task<Campaign?> GetByIdAsync(string id)
    {
        var document = await _collection
            .Find(x => x.Id == id)
            .FirstOrDefaultAsync();

        return document is null ? null : _mapper.Map<Campaign>(document);
    }

    public async Task<Campaign> CreateAsync(Campaign campaign)
    {
        var document = _mapper.Map<CampaignDocument>(campaign);
        await _collection.InsertOneAsync(document);
        return _mapper.Map<Campaign>(document);
    }

    public async Task<bool> ReplaceAsync(string id, Campaign campaign)
    {
        var document = _mapper.Map<CampaignDocument>(campaign);
        document.Id = id;

        var result = await _collection.ReplaceOneAsync(x => x.Id == id, document);
        return result.MatchedCount > 0;
    }

    public async Task<bool> UpdateAsync(string id, UpdateCampaignDto dto)
    {
        var updates = new List<UpdateDefinition<CampaignDocument>>();
        var update = Builders<CampaignDocument>.Update;

        if (dto.Title is not null)
            updates.Add(update.Set(x => x.Title, dto.Title));

        if (dto.Description is not null)
            updates.Add(update.Set(x => x.Description, dto.Description));

        if (dto.TargetAmount > 0)
            updates.Add(update.Set(x => x.TargetAmount, dto.TargetAmount));

        if (dto.Status is not null)
            updates.Add(update.Set(x => x.Status, dto.Status));

        if (updates.Count == 0)
            return false;

        var result = await _collection.UpdateOneAsync(x => x.Id == id, update.Combine(updates));
        return result.ModifiedCount > 0 || result.MatchedCount > 0;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _collection.DeleteOneAsync(x => x.Id == id);
        return result.DeletedCount > 0;
    }
}