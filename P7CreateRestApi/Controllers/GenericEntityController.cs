using Dot.Net.WebApi.Models.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Dot.Net.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class GenericEntityController<TEntity, TViewModel, TService>
        : ControllerBase
        where TEntity : class
        where TViewModel : class, new()
        where TService : IGenericService<TEntity, TViewModel>
    {
        protected readonly TService _service;

        public GenericEntityController(TService service)
        {
            _service = service;
        }

        [HttpGet("List")]
        public virtual async Task<IActionResult> HomeViewModel()
        {
            return Ok(await GetViewModelListAsync());
        }

        [HttpPost()]
        public virtual async Task<IActionResult> Create([FromBody] TViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var id = await _service.AddAsync(viewModel);

            //return CreatedAtAction(
            //    nameof(Read),
            //    new { id },
            //    viewModel);

            return Ok(await GetViewModelListAsync());
        }

        [HttpGet("{id}")]
        public virtual async Task<IActionResult> Read(int id)
        {
            var viewModel = await _service.GetViewModelAsync(id);

            return Ok(viewModel);
        }

        [HttpPut()]
        public virtual async Task<IActionResult> Update([FromBody] TViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            await _service.UpdateAsync(viewModel);

            return Ok(await GetViewModelListAsync());
        }

        [HttpDelete("{id}")]
        public virtual async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);

            return Ok(await GetViewModelListAsync());
        }


        private async Task<List<TViewModel>> GetViewModelListAsync()
        {
            return await _service.GetAllViewModelsAsync();
        }
    }
}
