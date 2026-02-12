using Microsoft.AspNetCore.Mvc;

namespace WebAPIDemoController.Controllers
{

    [ApiController]
    [Route("api/[controller]")] //base uri
    public class ShirtController: ControllerBase
    {
        [HttpGet]
        public string GetShirts()
        {
            return "Returning all the shirts";
        }

        [HttpGet("{id}")]
        public string GetShirtById(int id)
        {
            return $"Reading shirt with Id: {id}";
        }

        [HttpPost]
        public string CreateShirt()
        {
            return "Creating new shirt";
        }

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


    //[ApiController]
    //public class ShirtController : ControllerBase
    //{
    //    //these are known as action methods

    //    [HttpGet]
    //    [Route("/shirts")]

    //    public string GetShirts()
    //    {
    //        return "Reading all the shirts";
    //    }

    //    [HttpGet]
    //    [Route("/shirts/{id}")]
    //    public string GetShirtById(int id)
    //    {
    //        return $"Reading shirt with ID: {id}";
    //    }

    //    [HttpPost]
    //    [Route("/shirts")]
    //    public string CreateShirt()
    //    {
    //        return "Creating a shirt";
    //    }

    //    [HttpPut]
    //    [Route("/shirts/{id}")]
    //    public string UpdateShirt(int id)
    //    {
    //        return $"Updating shirt with Id: {id}";
    //    }

    //    [HttpDelete]
    //    [Route("/shirts/{id}")]
    //    public string DeleteShirt(int id)
    //    {
    //        return $"Deleting a shirt with ID: {id}";
    //    }
    //}
}
