using Dot.Net.WebApi.Data;
using Dot.Net.WebApi.Models.Entities;
using Dot.Net.WebApi.Repositories.Interfaces;

namespace Dot.Net.WebApi.Repositories
{
    public class TradeRepository : GenericRepository<Trade>, ITradeRepository
    {
        public TradeRepository(LocalDbContext context) : base(context)
        {
        }
    }
}
