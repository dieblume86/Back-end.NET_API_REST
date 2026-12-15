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

        [HttpGet("list")]
        public virtual async Task<IActionResult> Home()
        {
            var viewModels = await _service.GetAllViewModelsAsync();

            return Ok(viewModels);
        }

        [HttpPost("addEntity")]
        public virtual async Task<IActionResult> Create(
            [FromBody] TEntity entity)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var id = await _service.AddAsync(entity);

            return CreatedAtAction(
                nameof(Read),
                new { id },
                entity);
        }

        [HttpPost("addVM")]
        public virtual async Task<IActionResult> Create(
            [FromBody] TViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var id = await _service.AddAsync(viewModel);

            return CreatedAtAction(
                nameof(Read),
                new { id },
                viewModel);
        }

        [HttpGet("{id:int}")]
        public virtual async Task<IActionResult> Read(int id)
        {
            var viewModel = await _service.GetViewModelAsync(id);

            return Ok(viewModel);
        }

        [HttpPut("{id:int}")]
        public virtual async Task<IActionResult> Update(
            int id,
            [FromBody] TEntity entity)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            await _service.UpdateAsync(entity);

            var viewModels = await _service.GetAllViewModelsAsync();

            return Ok(viewModels);
        }

        [HttpDelete("{id:int}")]
        public virtual async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);

            var viewModels = await _service.GetAllViewModelsAsync();

            return Ok(viewModels);
        }
    }
}
