using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using PlanIt.Application.Exceptions;
using System.Net;
using System.Text.Json.Serialization;

namespace PlanIt.Application.Middlewares
{
    public class Error
    {
        public string Type { get; set; }
        public string Message { get; set; }
    }

    public class ExceptionMiddleware(ILogger<ExceptionMiddleware> _logger, RequestDelegate _next)
    {
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Something Went wrong while processing {httpContext.Request.Path}");
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        private Task HandleExceptionAsync(HttpContext httpContext, Exception exception)
        {
            httpContext.Response.ContentType = "application/json";
            HttpStatusCode statusCode;
            var error = new Error();
            switch (exception)
            {
                case NotFoundException notFoundException:
                    statusCode = HttpStatusCode.NotFound;
                    error.Type = "Not Found";
                    break;
                case BadRequestException badRequestException:
                    statusCode = HttpStatusCode.BadRequest;
                    error.Type = "Bad Request";
                    break;
                default:
                    statusCode = HttpStatusCode.InternalServerError;
                    error.Type = "Failure";
                    break;
            };
            error.Message = exception.Message;
            string response = JsonConvert.SerializeObject(error);
            httpContext.Response.StatusCode=(int)statusCode;
            return httpContext.Response.WriteAsync(response);
        }
    }
}
