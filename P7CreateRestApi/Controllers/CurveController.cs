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

        [HttpGet]
        [Route("list")]
        public IActionResult Home()
        {
            return Ok(_curvePointService.GetAllViewModels());
        }

        [HttpGet]
        public IActionResult Get(int id)
        {
            return View(_curvePointService.GetViewModel(id));
        }

        [HttpPost]
        [Route("add")]
        public IActionResult Validate([FromBody] CurvePoint curvePoint)
        {
            // TODO: check data valid and save to db, after saving return curvePoint list

            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var id = _curvePointService.Add(curvePoint);

            return RedirectToAction(nameof(Home));
        }

        [HttpGet]
        [Route("update")]
        public IActionResult ShowUpdateForm(int id)
        {
            // TODO: get CurvePoint by Id and to model then show to the form

            var vm = _curvePointService.GetViewModel(id);

            if (vm == null)
                return NotFound();

            return Ok(vm);
        }

        [HttpPost]
        [Route("update")]
        public IActionResult UpdateCurvePoint(int id, [FromBody] CurvePoint curvePoint)
        {
            // TODO: check required fields, if valid call service to update Curve and return Curve list
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            _curvePointService.Update(curvePoint);

            return Ok(_curvePointService.GetAllViewModels());
        }

        [HttpDelete]
        [Route("{id}")]
        public IActionResult DeleteBid(int id)
        {
            // TODO: Find Curve by Id and delete the Curve, return to Curve list
            _curvePointService.Delete(id);

            return Ok(_curvePointService.GetAllViewModels());
        }
    }
}