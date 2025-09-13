using Homework14_ASP.NET.Models;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Homework14_ASP.NET.Filters
{
    public class TimestampFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            foreach (var arg in context.ActionArguments.Values)
            {
                if (arg is TaskItem task)
                {
                    if (task.Id == 0)
                        task.CreatedAt = DateTime.Now;
                    else
                        task.UpdatedAt = DateTime.Now;
                }
            }
        }

        public void OnActionExecuted(ActionExecutedContext context){}
    }
}
