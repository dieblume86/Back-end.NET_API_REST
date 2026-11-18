using Dot.Net.WebApi.Domain;
using Dot.Net.WebApi.Models.Services.Interfaces;
using Dot.Net.WebApi.Repositories.Interfaces;

namespace Dot.Net.WebApi.Models.Services
{
    public class CurvePointService : GenericService<CurvePoint>, ICurvePointService
    {
        public CurvePointService(ICurvePointRepository repository) : base(repository)
        {
        }
    }
}
