using AutoMapper;
using Dot.Net.WebApi.Models.Entities;
using Dot.Net.WebApi.Models.ViewModels;

namespace Dot.Net.WebApi.Models.Profiles
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<User, UserViewModel>();
            CreateMap<UserViewModel, User>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
        }
    }
}
