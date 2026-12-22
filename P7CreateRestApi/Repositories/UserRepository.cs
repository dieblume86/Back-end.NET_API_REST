using Dot.Net.WebApi.Data;
using Dot.Net.WebApi.Models.Entities;
using Dot.Net.WebApi.Repositories.Interfaces;

namespace Dot.Net.WebApi.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(LocalDbContext context) : base(context)
        {
        }
    }
}
