using Microsoft.AspNetCore.Mvc;
using PeopleManager.Dto.Requests;
using PeopleManager.Model;
using PeopleManager.Services;

namespace PeopleManager.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeopleController(PersonService personService) : ControllerBase
    {

        //Find
        [HttpGet]
        public async Task<IActionResult> Find()
        {
            var people = await personService.Find();
            return Ok(people);
        }

        //Get
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get([FromRoute]int id)
        {
            var people = await personService.Get(id);
            return Ok(people);
        }

        //Create
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PersonRequest request)
        {
            var dbPerson = await personService.Create(request);
            return Ok(dbPerson);
        }

        //Update
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update([FromRoute]int id, [FromBody] PersonRequest request)
        {
            var dbPerson = await personService.Update(id, request);
            return Ok(dbPerson);
        }

        //Delete
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await personService.Delete(id);
            return Ok();
        }
    }
}
