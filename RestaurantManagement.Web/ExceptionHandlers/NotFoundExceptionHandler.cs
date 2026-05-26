using Microsoft.AspNetCore.Diagnostics;
using RestaurantManagement.Data.Exception;

namespace RestaurantManagement.Web.ExceptionHandlers
{
    public class NotFoundExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if (exception is PlayerNotFoundException || exception is RestaurantNotFoundException)
            {
                httpContext.Response.StatusCode = StatusCodes.Status404NotFound;
                httpContext.Response.ContentType = "application/json";
                
                await httpContext.Response.WriteAsJsonAsync(new
                {
                    Title = "Not Found",
                    StatusCode = 404,
                    Message = exception.Message,
                },
                cancellationToken);

                return true;
            }

            return false;
        }
    }
}
