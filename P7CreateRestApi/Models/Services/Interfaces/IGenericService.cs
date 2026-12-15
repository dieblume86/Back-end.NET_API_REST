namespace Dot.Net.WebApi.Models.Services.Interfaces
{
    public interface IGenericService<TEntity, TViewModel>
        where TEntity : class
        where TViewModel : class
    {
        Task<int> AddAsync(TEntity entity);
        Task<int> AddAsync(TViewModel viewModel);

        Task<TEntity> GetEntityAsync(int id);
        Task<TViewModel> GetViewModelAsync(int id);

        Task<List<TEntity>> GetAllEntitiesAsync();
        Task<List<TViewModel>> GetAllViewModelsAsync();

        Task UpdateAsync(TEntity entity);
        Task UpdateAsync(TViewModel viewModel);

        Task DeleteAsync(int id);
    }
}
