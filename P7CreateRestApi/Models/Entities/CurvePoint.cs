using System.ComponentModel.DataAnnotations;

namespace Dot.Net.WebApi.Models.Entities
{
    public class CurvePoint
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ne doit pas être vide.")]
        public byte? CurveId { get; set; }
        public DateTimeOffset? AsOfDate { get; set; }
        public double? Term { get; set; }
        public double? CurvePointValue { get; set; }
        public DateTimeOffset? CreationDate { get; set; }
    }
}