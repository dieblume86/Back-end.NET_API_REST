using AutoMapper;
using Dot.Net.WebApi.Models.Entities;
using Dot.Net.WebApi.Models.ViewModels;

namespace Dot.Net.WebApi.Models.Profiles
{
    public class BidProfile : Profile
    {
        public BidProfile()
        {
            CreateMap<Bid, BidViewModel>();
            CreateMap<BidViewModel, Bid>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
        }
    }
}
