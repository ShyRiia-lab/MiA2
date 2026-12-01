using AutoMapper;
using Crowdfunding_Platform.Models;

namespace Crowdfunding_Platform.Mappings;

public class CampaignProfile : Profile
{
    public CampaignProfile()
    {
        CreateMap<Campaign, CampaignResponseDto>();

        CreateMap<CreateCampaignDto, Campaign>();

        CreateMap<UpdateCampaignDto, Campaign>();

        CreateMap<Campaign, CampaignDocument>().ReverseMap();
    }
}

