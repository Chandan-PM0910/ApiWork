using System.Net;
using System.Text.Json;
using Serilog;

public class GlobalExceptionMiddleware
{   
    
    private readonly RequestDelegate _requestDelegage;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    public GlobalExceptionMiddleware(RequestDelegate requestDelegate,ILogger<GlobalExceptionMiddleware> logger)
    {
        _requestDelegage=requestDelegate;
        _logger=logger;
    }
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
          await _requestDelegage(context);
        }catch(Exception ex)
        {
         _logger.LogError(ex,"Unhandled Exception Occurred. Path: {Path}",context.Request.Path);
            
        await HandleExceptionAsync(context,ex);
        }
    }
    
   public async Task HandleExceptionAsync(HttpContext context,Exception ex)
    {
        context.Response.ContentType="application/json";
        context.Response.StatusCode=(int)HttpStatusCode.InternalServerError;

        var response=new
        {
            StatusCode=context.Response.StatusCode,
            Message= "Somthing Went wrong",
            Error=ex.Message
        };
        var json=JsonSerializer.Serialize(response);
        await context.Response.WriteAsync(json);
    }

}