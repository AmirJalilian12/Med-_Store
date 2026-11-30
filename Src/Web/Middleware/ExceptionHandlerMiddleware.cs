using Domain.Exceptions;
using System.Net;
using System.Text.Json;

namespace Web.Middleware
{
    public class ExceptionHandlerMiddleware
    {
        private readonly IWebHostEnvironment _env;
        private readonly ILoggerFactory _logger;
        private readonly RequestDelegate _next;
        public ExceptionHandlerMiddleware(IWebHostEnvironment env, ILoggerFactory logger, RequestDelegate next)
        {
            _env = env;
            _logger = logger;
            _next = next;
        }
        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception exception) when (!context.Response.HasStarted)
            {
                var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

                var result = HandleResult(context, exception, HandleServerError(context, options), options);
                if (context.Response.StatusCode == (int)HttpStatusCode.InternalServerError)
                    _logger.CreateLogger<ExceptionHandlerMiddleware>().LogError(
                        "Unhandled {ExceptionType} (request {TraceId}).", exception.GetType().Name, context.TraceIdentifier);
                await context.Response.WriteAsync(result);
            }
        }
        private static string HandleServerError(HttpContext context, JsonSerializerOptions options)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            return JsonSerializer.Serialize(new ApiExceptionsReturn(500, "خطای داخلی سرور."), options);
        }
        private static string HandleResult(HttpContext context , Exception exception , string result , JsonSerializerOptions options)
        {
            switch (exception)
            {
                case NotFoundException notFoundException:
                    context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                    result = JsonSerializer.Serialize(new ApiExceptionsReturn(404, notFoundException.Message, notFoundException.Messages, exception.Message),options);
                    break;
                case BadRequestException badRequestException:
                    context.Response.StatusCode= (int)HttpStatusCode.BadRequest;
                    result = JsonSerializer.Serialize(new ApiExceptionsReturn(400, badRequestException.Message, badRequestException.Messages, exception.Message),options);
                    break;
                case ValidationEntityException validationEntityException:
                    context.Response.StatusCode =(int)HttpStatusCode.BadRequest;
                    result = JsonSerializer.Serialize(new ApiExceptionsReturn(400, validationEntityException.Message, validationEntityException.Messages, exception.Message),options);
                    break;
            }
            return result;
        }
    }
}
