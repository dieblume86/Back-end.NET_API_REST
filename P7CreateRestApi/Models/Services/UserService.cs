using Dot.Net.WebApi.Models.Entities;
using Dot.Net.WebApi.Models.Services.Interfaces;
using Dot.Net.WebApi.Repositories.Interfaces;
using Dot.Net.WebApi.Models.ViewModels;
using AutoMapper;

namespace Dot.Net.WebApi.Models.Services
{
    public class UserService : GenericService<User, UserViewModel>, IUserService
    {
        public UserService(IUserRepository repository, IMapper mapper) : base(repository, mapper)
        {
        }
    }
}