using AutoMapper;
using Dot.Net.WebApi.Models.Entities;
using Dot.Net.WebApi.Models.ViewModels;

namespace Dot.Net.WebApi.Models.Profiles
{
    public class BidListProfile : Profile
    {
        public BidListProfile()
        {
            CreateMap<BidList, BidListViewModel>();
            CreateMap<BidListViewModel, BidList>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
        }
    }
}
