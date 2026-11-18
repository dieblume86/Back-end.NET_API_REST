using Dot.Net.WebApi.Models.Entities;
using Dot.Net.WebApi.Models.Services;
using Microsoft.AspNetCore.Mvc;

namespace Dot.Net.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CurveController : ControllerBase
    {
        private readonly CurvePointService _curvePointService;

        public CurveController(CurvePointService curvePointService)
        {
            _curvePointService = curvePointService;
        }

        [HttpGet]
        [Route("list")]
        public IActionResult Home()
        {
            return Ok();
        }

        [HttpGet]
        [Route("add")]
        public IActionResult AddCurvePoint([FromBody] CurvePoint curvePoint)
        {
            return Ok();
        }

        [HttpGet]
        [Route("validate")]
        public IActionResult Validate([FromBody] CurvePoint curvePoint)
        {
            // TODO: check data valid and save to db, after saving return curvePoint list

            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var id = _curvePointService.Add(curvePoint);

            return Ok(_curvePointService.GetAll());
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult ShowUpdateForm(int id)
        {
            // TODO: get CurvePoint by Id and to model then show to the form

            var entity = _curvePointService.Get(id);

            if (entity == null)
                return NotFound();

            return Ok(entity);
        }

        [HttpPost]
        [Route("{id}")]
        public IActionResult UpdateCurvePoint(int id, [FromBody] CurvePoint curvePoint)
        {
            // TODO: check required fields, if valid call service to update Curve and return Curve list
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            _curvePointService.Update(curvePoint);

            return Ok(_curvePointService.GetAll());
        }

        [HttpDelete]
        [Route("{id}")]
        public IActionResult DeleteBid(int id)
        {
            // TODO: Find Curve by Id and delete the Curve, return to Curve list
            _curvePointService.Delete(id);

            return Ok(_curvePointService.GetAll());
        }
    }
}