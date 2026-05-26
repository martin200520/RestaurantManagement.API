using Microsoft.AspNetCore.Diagnostics;
using RestaurantManagement.Data.Exception;

namespace RestaurantManagement.Web.ExceptionHandlers
{
    public class UnknownExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if (exception is ArgumentException || exception is PlayerNotFoundException || exception is RestaurantNotFoundException)
            {
                return false;
            }

            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            httpContext.Response.ContentType = "application/json";

            if (exception is UnknownServerException)
            {
                await httpContext.Response.WriteAsJsonAsync(new 
                {
                    Title = "Internal Server Error",
                    StatusCode = 500,
                    Message = exception.Message,
                }, 
                cancellationToken);

                return true;
            }
            
            await httpContext.Response.WriteAsJsonAsync(new
            {
                Title = "Internal Server Error",
                StatusCode = 500,
                Message = "An unexpected error occurred. Please try again later.",
            },
            cancellationToken);

            return true;
        }
    }
}
