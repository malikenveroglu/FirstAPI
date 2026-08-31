using FirstApi.Utilities.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace FirstApi.Handlers
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        async ValueTask<bool> IExceptionHandler.TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            ErrorResponse response = new("INTERNAL_SERVER_ERROR", 500, "INTERNAL SERVER ERROR");

            httpContext.Response.StatusCode = 500;

            await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

            return true;
        }
    }
}
