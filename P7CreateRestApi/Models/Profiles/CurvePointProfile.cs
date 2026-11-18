using AutoMapper;
using Dot.Net.WebApi.Models.Entities;
using Dot.Net.WebApi.Models.ViewModels;

namespace Dot.Net.WebApi.Models.Profiles
{
    public class CurvePointProfile : Profile
    {
        public CurvePointProfile()
        {
            CreateMap<CurvePoint, CurvePointViewModel>();
            CreateMap<CurvePointViewModel, CurvePoint>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
        }
    }
}
