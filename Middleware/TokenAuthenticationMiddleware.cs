using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;
using UserManagementAPI.Configuration;

namespace UserManagementAPI.Middleware
{
    public class TokenAuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string _validToken;

        public TokenAuthenticationMiddleware(
            RequestDelegate next,
            IOptions<AuthenticationSettings> authOptions)
        {
            _next = next;
            _validToken = authOptions.Value.ValidToken
                ?? throw new InvalidOperationException("ValidToken is not configured.");
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value;

            // Allow Swagger and static files to be accessed without a token
            if (path != null && (
                path.StartsWith("/index.html") ||
                path.StartsWith("/favicon.ico") ||
                path.StartsWith("/health") ||
                path.StartsWith("/swagger") ||
                path.StartsWith("/swagger-ui") ||
                path.StartsWith("/swagger/v1/swagger.json")
            ))
            {
                await _next(context);
                return;
            }

            // Check Authorization header
            if (!context.Request.Headers.TryGetValue("Authorization", out var token) ||
                token != $"Bearer {_validToken}")
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new { error = "Unauthorized" });
                return;
            }

            await _next(context);
        }
    }

    public static class TokenAuthenticationMiddlewareExtensions
    {
        public static IApplicationBuilder UseTokenAuthentication(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<TokenAuthenticationMiddleware>();
        }
    }
}
