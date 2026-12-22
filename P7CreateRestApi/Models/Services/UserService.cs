using AutoMapper;
using Azure.Core;
using Dot.Net.WebApi.Models.Entities;
using Dot.Net.WebApi.Models.Services.Interfaces;
using Dot.Net.WebApi.Models.ViewModels;
using Dot.Net.WebApi.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Dot.Net.WebApi.Models.Services
{
    //public class UserService : GenericService<User, UserViewModel>, IUserService
    //{
    //    private readonly UserManager<User> _userManager;

    //    public UserService(IUserRepository repository, IMapper mapper, UserManager<User> userManager) : base(repository, mapper)
    //    {
    //        _userManager = userManager;
    //    }

    //    //public async Task<UserViewModel> GetViewModelAsync(string id)
    //    //{
    //    //    var user = await _userManager.FindByIdAsync(id);
    //    //    var roles = await _userManager.GetRolesAsync(user);
    //    //    return new UserViewModel
    //    //    {
    //    //        UserName = user.UserName ?? string.Empty,
    //    //        Role = string.Join(", ", roles)
    //    //    };
    //    //}

    //    public  async Task<string> AddUserAsync(UserViewModel viewModel)
    //    {
    //        var user = new User
    //        {
    //            UserName = viewModel.Email,
    //            Email = viewModel.Email
    //        };

    //        var creationResult = await _userManager.CreateAsync(
    //            user,
    //            viewModel.Password);

    //        if (!creationResult.Succeeded)
    //        {
    //            var errors = string.Join(
    //                "; ",
    //                creationResult.Errors.Select(error => error.Description));

    //            throw new InvalidOperationException(
    //                $"La création de l'utilisateur a échoué : {errors}");
    //        }

    //        var roleResult = await _userManager.AddToRoleAsync(
    //            user,
    //            viewModel.Role);

    //        if (!roleResult.Succeeded)
    //        {
    //            await _userManager.DeleteAsync(user);

    //            var errors = string.Join(
    //                "; ",
    //                roleResult.Errors.Select(error => error.Description));

    //            throw new InvalidOperationException(
    //                $"L'attribution du rôle a échoué : {errors}");
    //        }

    //        return user.Id;
    //    }

    //    public override async Task<List<UserViewModel>> GetAllViewModelsAsync()
    //    {
    //        var users = await _repository.GetAllAsync();
    //        var viewModels = new List<UserViewModel>();

    //        foreach (var user in users)
    //        {
    //            var roles = await _userManager.GetRolesAsync(user);

    //            viewModels.Add(new UserViewModel
    //            {
    //                UserName = user.UserName ?? string.Empty,
    //                Role = string.Join(", ", roles)
    //            });
    //        }

    //        return viewModels;
    //    }

    //    //public async Task<IActionResult> CreateUserAsync(CreateUserRequest request)
    //    //{
    //    //    var user = new User
    //    //    {
    //    //        UserName = request.Email,
    //    //        Email = request.Email
    //    //    };

    //    //    var result = await _userManager.CreateAsync(user, request.Password);

    //    //    if (!result.Succeeded)
    //    //    {
    //    //        return BadRequest(result.Errors);
    //    //    }

    //    //    await _userManager.AddToRoleAsync(user, request.Role);

    //    //    return Ok();
    //    //}
    //}

    public class UserService : IUserService
    {
        protected readonly IUserRepository _repository;
        protected readonly IMapper _mapper;
        private readonly UserManager<User> _userManager;

        public UserService(UserManager<User> userManager, IUserRepository repository, IMapper mapper)
        {
            _userManager = userManager;
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<string> AddAsync(UserViewModel viewModel)
        {
            var user = new User
            {
                UserName = viewModel.Email,
                Email = viewModel.Email
            };

            var creationResult = await _userManager.CreateAsync(
                user,
                viewModel.Password);

            if (!creationResult.Succeeded)
            {
                var errors = string.Join(
                    "; ",
                    creationResult.Errors.Select(error => error.Description));

                throw new InvalidOperationException(
                    $"La création de l'utilisateur a échoué : {errors}");
            }

            var roleResult = await _userManager.AddToRoleAsync(
                user,
                viewModel.Role);

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);

                var errors = string.Join(
                    "; ",
                    roleResult.Errors.Select(error => error.Description));

                throw new InvalidOperationException(
                    $"L'attribution du rôle a échoué : {errors}");
            }

            return user.Id;
        }

        public async Task<List<UserViewModel>> GetAllViewModelsAsync()
        {

            //var users = await _repository.GetAllAsync();
            var users = _userManager.Users.ToList();
            var viewModels = new List<UserViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                var vm = _mapper.Map<UserViewModel>(user);
                vm.Role = string.Join(", ", roles);

                viewModels.Add(vm);
            }

            return viewModels;
        }

        public async Task DeleteAsync(string id)
        {
            await _userManager.DeleteAsync(await _userManager.FindByIdAsync(id));
        }

        public async Task<bool> ValidateUser(string email, string password)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user is null)
            {
                return false;
            }

            var passwordIsValid = await _userManager.CheckPasswordAsync(
                user,
                password);

            return passwordIsValid;
        }
    }
}