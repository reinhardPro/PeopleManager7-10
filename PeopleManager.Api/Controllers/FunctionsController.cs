using Microsoft.AspNetCore.Mvc;
using PeopleManager.Dto.Requests;
using PeopleManager.Services;

namespace PeopleManager.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FunctionsController(FunctionService functionService) : ControllerBase
    {

        //Find
        [HttpGet]
        public async Task<IActionResult> Find()
        {
            var result = await functionService.Find();
            return Ok(result);
        }

        //Get
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get([FromRoute]int id)
        {
            var result = await functionService.Get(id);
            return Ok(result);
        }

        //Create
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] FunctionRequest request)
        {
            var result = await functionService.Create(request);
            return Ok(result);
        }

        //Update
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update([FromRoute]int id, [FromBody] FunctionRequest request)
        {
            var result = await functionService.Update(id, request);
            return Ok(result);
        }

        //Delete
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await functionService.Delete(id);
            return Ok();
        }
    }
}
