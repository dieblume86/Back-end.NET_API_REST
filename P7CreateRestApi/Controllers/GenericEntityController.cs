using Dot.Net.WebApi.Models.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Dot.Net.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class GenericEntityController<TEntity, TViewModel, TService> : Controller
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
        public virtual IActionResult Home()
        {
            return Ok(_service.GetAllViewModels());
        }

        [HttpPost("addEntity")]
        public virtual IActionResult Create([FromBody] TEntity entity)
        {
            // TODO: check data valid and save to db, after saving return curvePoint list

            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var id = _service.Add(entity);

            return RedirectToAction(nameof(Home));
        }
        [HttpPost("addVM")]
        public virtual IActionResult Create([FromBody] TViewModel vm)
        {
            // TODO: check data valid and save to db, after saving return curvePoint list

            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var id = _service.Add(vm);

            return RedirectToAction(nameof(Home));
        }

        [HttpGet]
        public virtual IActionResult Read(int id)
        {
            // TODO: get Entity by Id and to model then show to the form

            var vm = _service.GetViewModel(id);

            if (vm == null)
                return NotFound();

            return Ok(_service.GetViewModel(id));
        }

        [HttpPost]
        [Route("update")]
        public virtual IActionResult Update(int id, [FromBody] TEntity entity)
        {
            // TODO: check required fields, if valid call service to update Entity and return Entity list
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            _service.Update(entity);

            return Ok(_service.GetAllViewModels());
        }

        [HttpDelete]
        [Route("{id}")]
        public virtual IActionResult Delete(int id)
        {
            // TODO: Find Entity by Id and delete the Entity, return to Entity list
            _service.Delete(id);

            return Ok(_service.GetAllViewModels());
        }
    }
}
