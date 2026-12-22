using Dot.Net.WebApi.Models.Entities;
using Dot.Net.WebApi.Models.Services.Interfaces;
using Dot.Net.WebApi.Models.ViewModels;
using Dot.Net.WebApi.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace Dot.Net.WebApi.Controllers
{
    //[ApiController]
    //[Route("[controller]")]
    //public class UserController : GenericEntityController<User, UserViewModel, IUserService>
    //{
    //    private readonly UserManager<User> _userManager;

    //    public UserController(UserManager<User> userManager, IUserService userService) : base(userService)
    //    {
    //        _userManager = userManager;
    //    }
    //}

    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly IUserService _service;

        public UserController(UserManager<User> userManager, IUserService userService)
        {
            _userManager = userManager;
            _service = userService;
        }

        [HttpGet("List")]
        public virtual async Task<IActionResult> Home()
        {
            return Ok(await GetViewModelListAsync());
        }

        [HttpPost()]
        public virtual async Task<IActionResult> Add([FromBody] UserViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var id = await _service.AddAsync(viewModel);

            return Ok(await GetViewModelListAsync());
        }

        [HttpDelete("{id}")]
        public virtual async Task<IActionResult> Delete(string id)
        {
            await _service.DeleteAsync(id);

            return Ok(await GetViewModelListAsync());
        }

        [HttpPost("{id}/change-password")]
        public async Task<IActionResult> ChangePassword(string id, [FromBody] ChangePasswordRequest request)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user is null)
            {
                return NotFound("Utilisateur introuvable.");
            }

            var result = await _userManager.ChangePasswordAsync(
                user,
                request.CurrentPassword,
                request.NewPassword);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            return Ok("Mot de passe modifié.");
        }

        [HttpPost("{id}/reset-password")]
        public async Task<IActionResult> ResetPassword(string id, [FromBody] ResetPasswordRequest request)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user is null)
            {
                return NotFound("Utilisateur introuvable.");
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            var result = await _userManager.ResetPasswordAsync(
                user,
                token,
                request.NewPassword);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            return Ok("Mot de passe réinitialisé.");
        }


        public sealed class ChangePasswordRequest
        {
            public string CurrentPassword { get; set; } = string.Empty;

            public string NewPassword { get; set; } = string.Empty;
        }

        public sealed class ResetPasswordRequest
        {
            public string NewPassword { get; set; } = string.Empty;
        }


        private async Task<List<UserViewModel>> GetViewModelListAsync()
        {
            return await _service.GetAllViewModelsAsync();
        }
    }
}