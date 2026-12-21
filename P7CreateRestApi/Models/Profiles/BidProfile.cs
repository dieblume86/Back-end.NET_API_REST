using AutoMapper;
using Dot.Net.WebApi.Models.Entities;
using Dot.Net.WebApi.Models.ViewModels;

namespace Dot.Net.WebApi.Models.Profiles
{
    public class BidProfile : Profile
    {
        public BidProfile()
        {
            CreateMap<BidList, BidViewModel>();
            CreateMap<BidViewModel, BidList>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
        }
    }
}
