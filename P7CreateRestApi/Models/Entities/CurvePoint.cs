namespace Dot.Net.WebApi.Models.Entities
{
    public class CurvePoint
    {
        public int Id { get; set; }

        public int CurveId { get; set; }
        //     public byte? CurveId { get; set; }
        public DateTimeOffset? AsOfDate { get; set; }
        public double? Term { get; set; }
        public double? CurvePointValue { get; set; }
        public DateTimeOffset? CreationDate { get; set; }
    }
}