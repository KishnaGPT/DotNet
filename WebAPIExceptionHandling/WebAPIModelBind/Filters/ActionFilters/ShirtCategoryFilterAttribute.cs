using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using WebAPIModelBind.Models;
using WebAPIModelBind.Models.Repositories;

namespace WebAPIModelBind.Filters.ActionFilters
{
    public class ShirtCategoryFilterAttribute: ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);

            var shirt = context.ActionArguments["shirt"] as Shirt;

            //if user trying to add shirt without providing shirt property

            if(shirt == null)
            {
                context.ModelState.AddModelError("shirt", "Shirt Object is null");

                var problemDetails = new ValidationProblemDetails(context.ModelState)
                {
                    Status = StatusCodes.Status400BadRequest
                };

                context.Result = new BadRequestObjectResult(problemDetails);
                
            }
            //if property provided
            else
            {
                var existingShirt = ShirtRepository.GetShirtByProperty(shirt.Brand, shirt.Gender, shirt.Color, shirt.Size);
                //if provided property already exists
                if(existingShirt != null)
                {
                    context.ModelState.AddModelError("shirt", "Shirt already exists! Please provide different shirt properties.");
                    var problemDetails = new ValidationProblemDetails(context.ModelState)
                    {
                        Status = StatusCodes.Status400BadRequest
                    };
                    context.Result = new BadRequestObjectResult(problemDetails);
                }
            }
        }
    }
}
