using Lesson_91.Core.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Lesson_91.Web.Filters;

public sealed class DomainExceptionFilterAttribute : ExceptionFilterAttribute
{
    public override void OnException(ExceptionContext context)
    {
        if (context.Exception is not DomainException domainException)
            return;

        var responseObject = new { message = domainException.Message };

        context.Result = domainException switch
        {
            SeatNotFoundException => new NotFoundObjectResult(responseObject),
            SessionNotFoundException => new NotFoundObjectResult(responseObject),
            _ => new BadRequestObjectResult(responseObject),
        };

        context.ExceptionHandled = true;
    }
}
