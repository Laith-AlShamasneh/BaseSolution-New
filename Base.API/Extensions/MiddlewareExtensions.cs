using Base.API.Middlewares;

namespace Base.API.Extensions;

public static class MiddlewareExtensions
{
    public static IApplicationBuilder UseCustomMiddlewares(
        this IApplicationBuilder app)
    {
        app.UseMiddleware<ExceptionMiddleware>();

        app.UseMiddleware<UserContextMiddleware>();

        return app;
    }
}
