using System.ComponentModel.DataAnnotations;

namespace Dot.Net.WebApi.Models.ViewModels
{
    public class UserViewModel
    {
        public string Id { get; set; }

        [Required(ErrorMessage = "Le nom d'utilisateur est obligatoire.")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
        public string Password { get; set; }

        [Required(ErrorMessage = "L'adresse e-mail est obligatoire.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Le rôle est obligatoire.")]
        public string Role { get; set; }
    }
}
