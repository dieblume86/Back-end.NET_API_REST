using Dot.Net.WebApi.Data;
using Dot.Net.WebApi.Models.Entities;
using Dot.Net.WebApi.Repositories.Interfaces;

namespace Dot.Net.WebApi.Repositories
{
    public class RatingRepository : GenericRepository<Rating>, IRatingRepository
    {
        public RatingRepository(LocalDbContext context) : base(context)
        {
        }
    }
}
