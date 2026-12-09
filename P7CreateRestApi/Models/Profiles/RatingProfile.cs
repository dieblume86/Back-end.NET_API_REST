using AutoMapper;
using Dot.Net.WebApi.Models.Entities;
using Dot.Net.WebApi.Models.ViewModels;

namespace Dot.Net.WebApi.Models.Profiles
{
    public class RatingProfile : Profile
    {
        public RatingProfile()
        {
            CreateMap<Rating, RatingViewModel>();
            CreateMap<RatingViewModel, Rating>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
        }
    }
}
