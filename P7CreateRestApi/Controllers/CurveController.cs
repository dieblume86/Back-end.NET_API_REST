using Dot.Net.WebApi.Models.Entities;
using Dot.Net.WebApi.Models.Services.Interfaces;
using Dot.Net.WebApi.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Dot.Net.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CurveController : ControllerBase
    {
        private readonly ICurvePointService _curvePointService;

        public CurveController(ICurvePointService curvePointService)
        {
            _curvePointService = curvePointService;
        }

        [HttpGet("list")]
        public async Task<IActionResult> Home()
        {
            return Ok(await GetListAsync());
        }



        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            // TODO: get CurvePoint by Id and to model then show to the form

            var viewModel = await _curvePointService.GetViewModelAsync(id);

            if (viewModel == null)
            {
                return NotFound();
            }

            return Ok(viewModel);
        }

        [HttpPost("add")]
        public async Task<IActionResult> Validate(
            [FromBody] CurvePoint curvePoint)
        {
            // TODO: check data valid and save to db, after saving return bid list

            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            await _curvePointService.AddAsync(curvePoint);

            return Ok(await GetListAsync());
        }

        [HttpPut("update/{id:int}")]
        public async Task<IActionResult> UpdateCurvePoint(
            int id,
            [FromBody] CurvePoint curvePoint)
        {
            // TODO: check required fields, if valid call service to update Curve and return Curve list

            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            curvePoint.Id = id;

            await _curvePointService.UpdateAsync(curvePoint);

            return Ok(await GetListAsync());
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCurvePoint(int id)
        {      
            // TODO: Find Curve by Id and delete the Curve, return to Curve list

            await _curvePointService.DeleteAsync(id);

            return Ok(await GetListAsync());
        }


        private async Task<List<CurvePointViewModel>> GetListAsync()
        {
            return await _curvePointService.GetAllViewModelsAsync();
        }
    }
}