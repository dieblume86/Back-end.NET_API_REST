using AutoMapper;
using Dot.Net.WebApi.Models.Services.Interfaces;
using Dot.Net.WebApi.Repositories.Interfaces;

namespace Dot.Net.WebApi.Models.Services
{
    public class GenericService<TEntity, TViewModel>
        : IGenericService<TEntity, TViewModel>
        where TEntity : class
        where TViewModel : class, new()
    {
        protected readonly IGenericRepository<TEntity> _repository;
        protected readonly IMapper _mapper;

        public GenericService(
            IGenericRepository<TEntity> repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public virtual async Task<int> AddAsync(TEntity entity)
        {
            return await _repository.AddAsync(entity);
        }

        public virtual async Task<int> AddAsync(TViewModel viewModel)
        {
            var entity = _mapper.Map<TEntity>(viewModel);

            return await _repository.AddAsync(entity);
        }

        public virtual async Task<TEntity> GetEntityAsync(int id)
        {
            return await _repository.GetAsync(id);
        }

        public virtual async Task<TViewModel> GetViewModelAsync(int id)
        {
            var entity = await _repository.GetAsync(id);

            return _mapper.Map<TViewModel>(entity);
        }

        public virtual async Task<List<TEntity>> GetAllEntitiesAsync()
        {
            return await _repository.GetAllAsync();
        }

        public virtual async Task<List<TViewModel>> GetAllViewModelsAsync()
        {
            var entities = await _repository.GetAllAsync();

            return _mapper.Map<List<TViewModel>>(entities);
        }

        public virtual async Task UpdateAsync(TEntity entity)
        {
            await _repository.UpdateAsync(entity);
        }

        public virtual async Task UpdateAsync(TViewModel viewModel)
        {
            var idProperty = viewModel.GetType().GetProperty("Id");

            if (idProperty == null)
            {
                var newEntity = _mapper.Map<TEntity>(viewModel);

                await _repository.UpdateAsync(newEntity);
                return;
            }

            var idValue = idProperty.GetValue(viewModel);
            var id = Convert.ToInt32(idValue ?? 0);

            if (id == 0)
            {
                var newEntity = _mapper.Map<TEntity>(viewModel);

                await _repository.AddAsync(newEntity);
                return;
            }

            var existingEntity = await _repository.GetAsync(id);

            _mapper.Map(viewModel, existingEntity);

            await _repository.UpdateAsync(existingEntity);
        }

        public virtual async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
