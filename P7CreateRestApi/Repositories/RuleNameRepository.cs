using Dot.Net.WebApi.Data;
using Dot.Net.WebApi.Models.Entities;
using Dot.Net.WebApi.Repositories.Interfaces;

namespace Dot.Net.WebApi.Repositories
{
    public class RuleNameRepository : GenericRepository<RuleName>, IRuleNameRepository
    {
        public RuleNameRepository(LocalDbContext context) : base(context)
        {
        }
    }
}