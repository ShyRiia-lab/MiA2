using AutoMapper;
using Crowdfunding_Platform2.Models;

namespace Crowdfunding_Platform2.Mappings;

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

