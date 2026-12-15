using AutoMapper;
using Dot.Net.WebApi.Models.Entities;
using Dot.Net.WebApi.Models.Services.Interfaces;
using Dot.Net.WebApi.Models.ViewModels;
using Dot.Net.WebApi.Repositories.Interfaces;

namespace Dot.Net.WebApi.Models.Services
{
    public class CurvePointService : GenericService<CurvePoint, CurvePointViewModel>, ICurvePointService
    {
        public CurvePointService(ICurvePointRepository repository, IMapper mapper) : base(repository, mapper)
        {
        }
    }
}
