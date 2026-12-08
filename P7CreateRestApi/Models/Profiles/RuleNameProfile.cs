using AutoMapper;
using Dot.Net.WebApi.Models.Entities;
using Dot.Net.WebApi.Models.ViewModels;

namespace Dot.Net.WebApi.Models.Profiles
{
    public class RuleNameProfile : Profile
    {
        public RuleNameProfile()
        {
            CreateMap<RuleName, RuleNameViewModel>();
            CreateMap<RuleNameViewModel, RuleName>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
        }
    }
}