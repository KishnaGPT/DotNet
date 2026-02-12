using Microsoft.AspNetCore.Mvc;
using WebAPIModelBind.Filters;
using WebAPIModelBind.Filters.ActionFilters;
using WebAPIModelBind.Filters.ExceptionFilters;
using WebAPIModelBind.Models;
using WebAPIModelBind.Models.Repositories;

namespace WebAPIModelBind.Controllers
{
    [ApiController]
    [Route("api/[controller]")] //base uri
    public class ShirtController : ControllerBase
    {

        [HttpGet]
        public IActionResult GetShirts()
        {
            return Ok(ShirtRepository.GetShirts());
        }

        [HttpGet("{id}")]
        [ShirtIdFilter]
        public IActionResult GetShirtById(int id)
        {
            return Ok(ShirtRepository.GetShirtById(id)); 
        }

        [HttpPost]
        [ShirtCategoryFilter]
        public IActionResult CreateShirt([FromBody] Shirt shirt)
        {

            ShirtRepository.AddShirt(shirt);

            return CreatedAtAction(nameof(GetShirtById), new {id=shirt.Id}, shirt);

     
        }


        [HttpPut("{id}")]
        [ShirtIdFilter]
        [ShirtUpdateFilter]
        [ShirtHandleUpdateExceptionFilter]
        public IActionResult UpdateShirt(int id, Shirt shirt)
        {
           
             ShirtRepository.UpdateShirt(shirt);
             return NoContent();

            //return Ok($"Updating shirt with Id: {id}");
        }

        [HttpDelete("{id}")]
        [ShirtIdFilter]
        public IActionResult DeleteShirt(int id)
        {
            var shirt = ShirtRepository.GetShirtById(id);
            ShirtRepository.DeleteShirt(id);
            return Ok(shirt);
        }
    }
}