using Microsoft.AspNetCore.Diagnostics;
using System.Reflection.Metadata.Ecma335;

namespace RestaurantManagement.Web.ExceptionHandlers
{
    public class ArgumentExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if (exception is ArgumentException)
            {
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                httpContext.Response.ContentType = "application/json";

                await httpContext.Response.WriteAsJsonAsync(new
                {
                    Title = "Bad Request",
                    StatusCode = 400,
                    Message = exception.Message,
                },
                cancellationToken);

                return true;
            }

            return false;
        }
    }
}
