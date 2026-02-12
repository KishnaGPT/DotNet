using Microsoft.AspNetCore.Mvc;
using WebAPIModelBind.Models;

namespace WebAPIModelBind.Controllers
{
    [ApiController]
    [Route("api/[controller]")] //base uri
    public class ShirtController : ControllerBase
    {
        [HttpGet]
        public string GetShirts()
        {
            return "Returning all the shirts";
        }

        //[HttpGet("{id}")]
        //public string GetShirtById(int id, [FromHeader(Name ="color")] string color)
        //{
        //    return $"Reading shirt with Id: {id} Color: {color}";
        //}

        //[HttpGet("{id}")]
        //public string GetShirtById(int id, [FromQuery] string color)
        //{
        //    return $"Reading shirt with Id: {id} Color: {color}";
        //}

        //[HttpGet("{id}")]
        //public string GetShirtById(int id, [FromRoute] string color)
        //{
        //    return $"Reading shirt with Id: {id} Color: {color}";
        //}

        [HttpGet("{id}")]
        public string GetShirtById(int id)
        {
            return $"Reading shirt with Id: {id}";
        }

        //[HttpPost]
        //public string CreateShirt([FromForm] Shirt shirt)
        //{
        //    return "Creating new shirt";
        //}

        [HttpPost]
        public string CreateShirt([FromBody] Shirt shirt)
        {
            return "Creating new shirt";
        }

        //[HttpPost]
        //public string CreateShirt()
        //{
        //    return "Creating new shirt";
        //}

        [HttpPut("{id}")]
        public string UpdateShirt(int id)
        {
            return $"Updating shirt with Id: {id}";
        }

        [HttpDelete("{id}")]
        public string DeleteShirt(int id)
        {
            return $"Deleting Shirt with Id: {id}";
        }
    }
}