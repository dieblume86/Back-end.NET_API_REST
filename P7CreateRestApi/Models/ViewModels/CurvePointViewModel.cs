using System.ComponentModel.DataAnnotations;

namespace Dot.Net.WebApi.Models.ViewModels
{
    public class CurvePointViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ne doit pas être vide.")]
        public int CurveId { get; set; }    //Supprimer
        public DateTimeOffset? AsOfDate { get; set; }   //Inutile car c'est une requête qui va chercher la date du jour
        public double? Term { get; set; }   //Durée du point de la courbe, en années, par exemple 0.25 pour 3 mois, 0.5 pour 6 mois, 1 pour 1 an, etc.
        public double? CurvePointValue { get; set; }

        [Required(ErrorMessage = "Ne doit pas être vide.")]
        public DateTimeOffset CreationDate { get; set; }
    }
}
