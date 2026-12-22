using Dot.Net.WebApi.Data;
using Dot.Net.WebApi.Models.Entities;
using Dot.Net.WebApi.Repositories.Interfaces;

namespace Dot.Net.WebApi.Repositories
{
    public class BidRepository : GenericRepository<BidList>, IBidListRepository
    {
        public BidRepository(LocalDbContext context) : base(context)
        {
        }
    }
}
