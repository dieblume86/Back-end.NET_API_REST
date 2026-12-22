using Dot.Net.WebApi.Models.Entities;
using Dot.Net.WebApi.Models.ViewModels;

namespace Dot.Net.WebApi.Models.Services.Interfaces
{
    public interface IUserService : IGenericService<User, UserViewModel>
    {
    }
}