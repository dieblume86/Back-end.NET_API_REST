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
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IMapper _mapper;

        public UserService(UserManager<User> userManager, RoleManager<IdentityRole> roleManager, IMapper mapper)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _mapper = mapper;
        }

        public async Task<string> AddAsync(string password,UserViewModel viewModel)
        {
            var user = new User
            {
                UserName = viewModel.UserName,
                Email = viewModel.Email
            };

            var creationResult = await _userManager.CreateAsync(
                user,
                password);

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

        public Task<UserViewModel> GetViewModelAsync(string id)
        {
        var user = _userManager.FindByIdAsync(id).Result;
            var roles = _userManager.GetRolesAsync(user).Result;

            var vm = _mapper.Map<UserViewModel>(user);
            vm.Role = string.Join(", ", roles);

            return Task.FromResult(vm);
        }

        public async Task<List<UserViewModel>> GetAllViewModelsAsync()
        {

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

        public virtual async Task UpdateAsync(UserViewModel viewModel)
        {
            var user = await _userManager.FindByIdAsync(viewModel.Id);

            if (user is null)
            {
                throw new KeyNotFoundException(
                    $"L'utilisateur '{viewModel.Id}' est introuvable.");
            }

            if (!await _roleManager.RoleExistsAsync(viewModel.Role))
            {
                throw new InvalidOperationException(
                    $"Le rôle '{viewModel.Role}' n'existe pas.");
            }

            user.UserName = viewModel.UserName;
            user.Email = viewModel.Email;

            var updateResult = await _userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
            {
                var errors = string.Join(
                    "; ",
                    updateResult.Errors.Select(error => error.Description));

                throw new InvalidOperationException(
                    $"La mise à jour de l'utilisateur a échoué : {errors}");
            }

            var currentRoles = await _userManager.GetRolesAsync(user);

            if (!currentRoles.Contains(
                    viewModel.Role,
                    StringComparer.OrdinalIgnoreCase))
            {
                var removeRolesResult = await _userManager.RemoveFromRolesAsync(
                    user,
                    currentRoles);

                if (!removeRolesResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Les anciens rôles n'ont pas pu être supprimés.");
                }

                var addRoleResult = await _userManager.AddToRoleAsync(
                    user,
                    viewModel.Role);

                if (!addRoleResult.Succeeded)
                {
                    var errors = string.Join(
                        "; ",
                        addRoleResult.Errors.Select(error => error.Description));

                    throw new InvalidOperationException(
                        $"Le nouveau rôle n'a pas pu être attribué : {errors}");
                }
            }

            //if (!string.IsNullOrWhiteSpace(viewModel.Password))
            //{
            //    var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            //    var passwordResult = await _userManager.ResetPasswordAsync(
            //        user,
            //        token,
            //        viewModel.Password);

            //    if (!passwordResult.Succeeded)
            //    {
            //        var errors = string.Join(
            //            "; ",
            //            passwordResult.Errors.Select(error => error.Description));

            //        throw new InvalidOperationException(
            //            $"Le mot de passe n'a pas pu être modifié : {errors}");
            //    }
            //}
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