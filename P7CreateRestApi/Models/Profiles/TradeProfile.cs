using AutoMapper;
using Dot.Net.WebApi.Models.Entities;
using Dot.Net.WebApi.Models.ViewModels;

namespace Dot.Net.WebApi.Models.Profiles
{
    public class TradeProfile : Profile
    {
        public TradeProfile()
        {
            CreateMap<Trade, TradeViewModel>();
            CreateMap<TradeViewModel, Trade>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
        }
    }
}
