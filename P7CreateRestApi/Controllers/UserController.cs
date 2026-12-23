using Dot.Net.WebApi.Models.Entities;
using Dot.Net.WebApi.Models.Services.Interfaces;
using Dot.Net.WebApi.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Dot.Net.WebApi.Controllers
{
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
        public virtual async Task<IActionResult> Add(string password, [FromBody] UserViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var id = await _service.AddAsync(password, viewModel);

            return Ok(await GetViewModelListAsync());
        }


        [HttpGet("{id}")]
        public virtual async Task<IActionResult> Get(string id)
        {
            var viewModel = await _service.GetViewModelAsync(id);

            return Ok(viewModel);
        }

        [HttpPut()]
        public virtual async Task<IActionResult> Update([FromBody] UserViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                await _service.UpdateAsync(viewModel);

                return Ok(await GetViewModelListAsync());
            }
            catch (KeyNotFoundException exception)
            {
                return NotFound(exception.Message);
            }
            catch (InvalidOperationException exception)
            {
                return BadRequest(exception.Message);
            }
        }

        //[HttpDelete("{id}")]
        //public virtual async Task<IActionResult> Delete(string id)
        //{
        //    await _service.DeleteAsync(id);

        //    return Ok(await GetViewModelListAsync());
        //}

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(string id)
        {
            var userToDelete = await _userManager.FindByIdAsync(id);

            if (userToDelete is null)
            {
                return NotFound("Utilisateur introuvable.");
            }

            var currentUserId = _userManager.GetUserId(User);
            var isAdmin = User.IsInRole("Admin");
            var isCurrentUser = string.Equals(
                currentUserId,
                id,
                StringComparison.Ordinal);

            if (!isAdmin && !isCurrentUser)
            {
                return Forbid();
            }

            var result = await _userManager.DeleteAsync(userToDelete);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            return NoContent();
        }


        [HttpPost("{id}/change-password")]
        public async Task<IActionResult> ChangePassword(string id, string currentPassword, string newPassword)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user is null)
            {
                return NotFound("Utilisateur introuvable.");
            }

            var result = await _userManager.ChangePasswordAsync(
                user,
                currentPassword,
                newPassword);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            return Ok("Mot de passe modifié.");
        }

        [HttpPost("{id}/generate-reset-token")]
        public async Task<IActionResult> GenerateResetToken(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user is null)
            {
                return NotFound("Utilisateur introuvable.");
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            return Ok(new
            {
                token
            });
        }

        [HttpPost("{id}/reset-password")]
        public async Task<IActionResult> ResetPassword(string id, string token, string newPassword)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var user = await _userManager.FindByIdAsync(id);

            if (user is null)
            {
                return NotFound("Utilisateur introuvable.");
            }

            var result = await _userManager.ResetPasswordAsync(
                user,
                token,
                newPassword);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            return Ok("Mot de passe réinitialisé.");
        }

        [HttpPost("{id}/reset-password2")]
        public async Task<IActionResult> ResetPassword2(string id, string newPassword)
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
                newPassword);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            return Ok("Mot de passe réinitialisé.");
        }


        //public sealed class ChangePasswordRequest
        //{
        //    public string CurrentPassword { get; set; } = string.Empty;

        //    public string NewPassword { get; set; } = string.Empty;
        //}

        //public sealed class ResetPasswordRequest
        //{
        //    public string NewPassword { get; set; } = string.Empty;
        //}


        private async Task<List<UserViewModel>> GetViewModelListAsync()
        {
            return await _service.GetAllViewModelsAsync();
        }
    }
}