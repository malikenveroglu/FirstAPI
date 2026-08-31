using FirstApi.Utilities.Exceptions;
using A=FirstApi.Utilities.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace FirstApi.Handlers
{
    public class AppExceptionHandler : IExceptionHandler
    {
        async ValueTask<bool> IExceptionHandler.TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if(exception is not A.ApplicationException ex)
            {
                return false;
            }

            ErrorResponse response = new(ex.ErrorCode, ex.StatusCode, ex.Message);

            httpContext.Response.StatusCode = ex.StatusCode;

            await httpContext.Response.WriteAsJsonAsync(response);

            return true;
        }
    }
}
