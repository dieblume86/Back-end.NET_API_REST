using Dot.Net.WebApi.Models.Entities;
using Dot.Net.WebApi.Models.ViewModels;
using System.Security.Claims;

namespace Dot.Net.WebApi.Models.Services.Interfaces
{
    //public interface IUserService : IGenericService<User, UserViewModel>
    //{
    //}

    public interface IUserService
    {
        Task<string> AddAsync(string password, UserViewModel viewModel);

        Task<UserViewModel> GetViewModelAsync(string id);

        Task<List<UserViewModel>> GetAllViewModelsAsync();

        Task UpdateAsync(UserViewModel viewModel);

        Task DeleteAsync(string id);
        Task DeleteAsync(string id, ClaimsPrincipal user);
    }
}