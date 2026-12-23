using Dot.Net.WebApi.Models.Entities;
using Dot.Net.WebApi.Models.Services.Interfaces;
using Dot.Net.WebApi.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dot.Net.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RuleNameController : GenericEntityController<RuleName, RuleNameViewModel, IRuleNameService>
    {
        public RuleNameController(IRuleNameService ruleNameService) : base(ruleNameService)
        {
        }

        [HttpPut()]
        [Authorize(Roles = "Admin, User")]
        public override Task<IActionResult> Update([FromBody] RuleNameViewModel viewModel)
        {
            return base.Update(viewModel);
        }

        //[HttpGet]
        //[Route("list")]
        //public IActionResult Home()
        //{
        //    // TODO: find all RuleName, add to model
        //    return Ok(_ruleNameService.GetAllViewModels());
        //}

        ////[HttpGet]
        ////[Route("add")]
        ////public IActionResult AddRuleName([FromBody]RuleName rule)
        ////{
        ////    if (!ModelState.IsValid)
        ////    {
        ////        return ValidationProblem(ModelState);
        ////    }

        ////    var id = _ruleNameService.Add(rule);

        ////    return RedirectToAction(nameof(Home));
        ////}
        //[HttpGet]
        //public IActionResult Get(int id)
        //{
        //    return View(_ruleNameService.GetViewModel(id));
        //}

        //[HttpPost]
        //[Route("validate")]
        //public IActionResult Validate([FromBody]RuleName rule)
        //{
        //    // TODO: check data valid and save to db, after saving return RuleName list
        //    if (!ModelState.IsValid)
        //    {
        //        return ValidationProblem(ModelState);
        //    }

        //    var id = _ruleNameService.Add(rule);

        //    return RedirectToAction(nameof(Home));
        //}

        //[HttpGet]
        //[Route("update/{id}")]
        //public IActionResult ShowUpdateForm(int id)
        //{
        //    // TODO: get RuleName by Id and to model then show to the form
        //    return Ok();
        //}

        //[HttpPost]
        //[Route("update/{id}")]
        //public IActionResult UpdateRuleName(int id, [FromBody] RuleName rating)
        //{
        //    // TODO: check required fields, if valid call service to update RuleName and return RuleName list
        //    return Ok();
        //}

        //[HttpDelete]
        //[Route("{id}")]
        //public IActionResult DeleteRuleName(int id)
        //{
        //    // TODO: Find RuleName by Id and delete the RuleName, return to Rule list
        //    return Ok();
        //}
    }
}