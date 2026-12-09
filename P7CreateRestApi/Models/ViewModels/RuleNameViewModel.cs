using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace Dot.Net.WebApi.Models.ViewModels
{
    public class RuleNameViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ne doit pas être vide.")]
        public string Name { get; set; }
        public string? Description { get; set; }
        //public string? Json { get; set; }
        //public string? Template { get; set; }


        //public string? SqlStr { get; set; }
        //public string? SqlPart { get; set; }
    }
}
