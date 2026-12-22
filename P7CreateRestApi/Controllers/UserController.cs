using Dot.Net.WebApi.Models.Entities;
using Dot.Net.WebApi.Models.Services.Interfaces;
using Dot.Net.WebApi.Models.ViewModels;
using Dot.Net.WebApi.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace Dot.Net.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : GenericEntityController<User, UserViewModel, IUserService>
    {
        private readonly UserManager<User> _userManager;

        public UserController(UserManager<User> userManager, IUserService userService) : base(userService)
        {
            _userManager = userManager;
        }


        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var user = new User
            {
                UserName = request.Email,
                Email = request.Email,
            };

            var creationResult = await _userManager.CreateAsync(
                user,
                request.Password);

            if (!creationResult.Succeeded)
            {
                return BadRequest(creationResult.Errors);
            }

            var roleResult = await _userManager.AddToRoleAsync(
                user,
                request.Role);

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                return BadRequest(roleResult.Errors);
            }

            return Ok(new
            {
                user.Id,
                user.Email,
                Role = request.Role
            });
        }
    }


    public sealed class RegisterRequest
    {
        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string Role { get; set; } = "User";
    }
}