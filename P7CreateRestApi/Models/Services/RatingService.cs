using Dot.Net.WebApi.Models.Entities;
using Dot.Net.WebApi.Models.Services.Interfaces;
using Dot.Net.WebApi.Repositories.Interfaces;
using Dot.Net.WebApi.Models.ViewModels;
using AutoMapper;
namespace Dot.Net.WebApi.Models.Services
{
    public class RatingService : GenericService<Rating, RatingViewModel>, IRatingService
    {
        public RatingService(IRatingRepository repository, IMapper mapper) : base(repository, mapper)
        {
        }
    }
}