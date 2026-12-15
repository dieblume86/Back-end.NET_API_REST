using Dot.Net.WebApi.Models.Entities;
using Dot.Net.WebApi.Models.Services;
using Dot.Net.WebApi.Models.Services.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Dot.Net.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CurveController : Controller
    {
        private readonly ICurvePointService _curvePointService;

        public CurveController(ICurvePointService curvePointService)
        {
            _curvePointService = curvePointService;
        }

        [HttpGet("list")]
        public async Task<IActionResult> Home()
        {
            var viewModels = await _curvePointService.GetAllViewModelsAsync();

            return Ok(viewModels);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var viewModel = await _curvePointService.GetViewModelAsync(id);

            return Ok(viewModel);
        }

        [HttpPost("add")]
        public async Task<IActionResult> Validate(
            [FromBody] CurvePoint curvePoint)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var id = await _curvePointService.AddAsync(curvePoint);

            return CreatedAtAction(
                nameof(Get),
                new { id },
                curvePoint);
        }

        [HttpPut("update/{id:int}")]
        public async Task<IActionResult> UpdateCurvePoint(
            int id,
            [FromBody] CurvePoint curvePoint)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            curvePoint.Id = id;

            await _curvePointService.UpdateAsync(curvePoint);

            return Ok(await _curvePointService.GetAllViewModelsAsync());
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCurvePoint(int id)
        {
            await _curvePointService.DeleteAsync(id);

            return Ok(await _curvePointService.GetAllViewModelsAsync());
        }
    }
}