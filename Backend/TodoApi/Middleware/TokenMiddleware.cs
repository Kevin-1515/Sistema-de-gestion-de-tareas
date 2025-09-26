using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace TodoApi.Middleware
{
    public class TokenMiddleware
    {
        private readonly RequestDelegate _next;

        public TokenMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            // Solo protegemos rutas de tareas
            if (context.Request.Path.StartsWithSegments("/api/task"))
            {
                if (!context.Request.Headers.TryGetValue("Authorization", out var token))
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Token requerido");
                    return;
                }

                // Token simulado: "Bearer simulated-jwt-token-for-user-{id}"
                if (!token.ToString().StartsWith("Bearer simulated-jwt-token-for-user-"))
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Token inválido");
                    return;
                }
            }

            await _next(context);
        }
    }

    // Extensión para registrar el middleware
    public static class TokenMiddlewareExtensions
    {
        public static IApplicationBuilder UseTokenMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<TokenMiddleware>();
        }
    }
}