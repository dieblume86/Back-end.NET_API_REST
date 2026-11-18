namespace Dot.Net.WebApi.Models.Services.Interfaces
{
    public interface IGenericService<Entity, ViewModel>
        where Entity : class
        where ViewModel : class
    {
        int Add(Entity entity);
        int Add(ViewModel viewModel);
        Entity Get(int id);
        List<Entity> GetAll();
        void Update(Entity entity);
        void Update(ViewModel viewModel);

        void Delete(int id);
    }
}
