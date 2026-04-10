using System.Net;
using System.Text.Json;
using EnglobaSystem.Api.Application.Exceptions;
using EnglobaSystem.Api.Domain.Abstractions;

namespace EnglobaSystem.Api.Web.Middleware;

public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ocorreu um erro não esperado: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        
        var statusCode = (int)HttpStatusCode.InternalServerError;
        object response;

        switch (exception)
        {
            case DomainException domainEx:
                statusCode = (int)HttpStatusCode.BadRequest; 
                response = new { 
                    error = domainEx.Error!.Code, 
                    message = domainEx.Error.Message 
                };
                break;

            case AppException appEx:
                statusCode = appEx.Error!.Code.Contains("NOT_FOUND") 
                    ? (int)HttpStatusCode.NotFound 
                    : (int)HttpStatusCode.BadRequest;
                
                response = new { 
                    error = appEx.Error.Code, 
                    message = appEx.Error.Message 
                };
                break;

            default:
                response = new { 
                    error = "INTERNAL_SERVER_ERROR", 
                    message = "Ocorreu um erro interno no servidor." 
                };
                break;
        }

        context.Response.StatusCode = statusCode;
        return context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}