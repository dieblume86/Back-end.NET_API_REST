using Dot.Net.WebApi.Data;
using Dot.Net.WebApi.Models.Entities;
using Dot.Net.WebApi.Repositories.Interfaces;

namespace Dot.Net.WebApi.Repositories
{
    public class CurvePointRepository : GenericRepository<CurvePoint>, ICurvePointRepository
    {
        public CurvePointRepository(LocalDbContext context) : base(context)
        {
        }
    }
}
