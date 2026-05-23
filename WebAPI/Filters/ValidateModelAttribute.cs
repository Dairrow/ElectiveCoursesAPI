using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ElectiveCourses.WebApi.Filters
{
    public class ValidateModelAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                var errors = context.ModelState
                    .Where(e => e.Value?.Errors.Count > 0)
                    .SelectMany(e => e.Value!.Errors.Select(x => new
                    {
                        Field = e.Key,
                        Message = x.ErrorMessage
                    }))
                    .ToList();

                var result = new BadRequestObjectResult(new
                {
                    Message = "Ошибка валидации модели",
                    Errors = errors
                });
                context.Result = result;
            }
        }
    }
}