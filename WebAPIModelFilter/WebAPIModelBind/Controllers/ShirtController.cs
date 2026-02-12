using Microsoft.AspNetCore.Mvc;
using WebAPIModelBind.Filters;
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
        public IActionResult UpdateShirt(int id, Shirt shirt)
        {
           
            try
            {
                ShirtRepository.UpdateShirt(shirt);
            }
            catch
            {
                if (!ShirtRepository.ShirtExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw; //Geneic exception handler will catch this and return 500 Internal Server Error
                }
            }
            

            return NoContent();

            //return Ok($"Updating shirt with Id: {id}");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteShirt(int id)
        {
            return Ok($"Deleting Shirt with Id: {id}");
        }
    }
}