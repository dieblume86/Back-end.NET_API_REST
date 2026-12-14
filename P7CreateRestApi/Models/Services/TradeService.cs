using Dot.Net.WebApi.Models.Entities;
using Dot.Net.WebApi.Models.Services.Interfaces;
using Dot.Net.WebApi.Repositories.Interfaces;
using Dot.Net.WebApi.Models.ViewModels;
using AutoMapper;
namespace Dot.Net.WebApi.Models.Services
{
    public class TradeService : GenericService<Trade, TradeViewModel>, ITradeService
    {
        public TradeService(ITradeRepository repository, IMapper mapper) : base(repository, mapper)
        {
        }
    }
}
