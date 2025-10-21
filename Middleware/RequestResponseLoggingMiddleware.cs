using Microsoft.AspNetCore.Http;
using System.Diagnostics;
using System.Threading.Tasks;

namespace UserManagementAPI.Middleware
{
    public class RequestResponseLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestResponseLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Log request
            var method = context.Request.Method;
            var path = context.Request.Path;
            Debug.WriteLine($"[Request] {method} {path}");

            // Process request
            await _next(context);

            // Log response
            var statusCode = context.Response.StatusCode;
            Debug.WriteLine($"[Response] {method} {path} - {statusCode}");
        }
    }

    // Extension method to register middleware easily
    public static class RequestResponseLoggingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRequestResponseLogging(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RequestResponseLoggingMiddleware>();
        }
    }
}
