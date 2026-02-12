using Microsoft.AspNetCore.Mvc;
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
            return Ok("Returning all the shirts");
        }

        [HttpGet("{id}")]
        public IActionResult GetShirtById(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var shirt = ShirtRepository.GetShirtById(id);
            
            if(shirt == null)
            {
                return NotFound();
            }
            return Ok(shirt);
        }

        //[HttpPost]
        //public string CreateShirt([FromForm] Shirt shirt)
        //{
        //    return "Creating new shirt";
        //}

        [HttpPost]
        public IActionResult CreateShirt([FromBody] Shirt shirt)
        {
            return Ok("Creating new shirt");
        }

        //[HttpPost]
        //public string CreateShirt()
        //{
        //    return "Creating new shirt";
        //}

        [HttpPut("{id}")]
        public IActionResult UpdateShirt(int id)
        {
            return Ok($"Updating shirt with Id: {id}");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteShirt(int id)
        {
            return Ok($"Deleting Shirt with Id: {id}");
        }
    }
}