namespace Dot.Net.WebApi.Models.Services.Interfaces
{
    public interface IGenericService<Entity, ViewModel>
        where Entity : class
        where ViewModel : class
    {
        int Add(Entity entity);
        int Add(ViewModel viewModel);

        Entity GetEntity(int id);
        ViewModel GetViewModel(int id);

        List<Entity> GetAllEntities();
        List<ViewModel> GetAllViewModels();

        void Update(Entity entity);
        void Update(ViewModel viewModel);

        void Delete(int id);
    }
}
