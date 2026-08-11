using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;


public class GlobalExceptionMiddleware2:IExceptionHandler
{   
    
   
    private readonly ILogger<GlobalExceptionMiddleware2> _logger;
    public GlobalExceptionMiddleware2(ILogger<GlobalExceptionMiddleware2> logger)
    {    
        _logger=logger;
    }
      

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        _logger.LogError("Unhandled exception occurred");
        httpContext.Response.StatusCode=(int)HttpStatusCode.InternalServerError;
        await httpContext.Response.WriteAsJsonAsync(
            new
            {
                Message="An error occurred",
                Error=exception.Message
            }
        ); 
        return true;
    }
}