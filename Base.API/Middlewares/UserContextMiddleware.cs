using Base.Domain.Common;

namespace Base.API.Middlewares;

public sealed class UserContextMiddleware(
    RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        string rawLanguage =
            context.Request.Headers.AcceptLanguage.FirstOrDefault()
            ?? "en";

        rawLanguage = rawLanguage
            .Split(',', ';')
            .FirstOrDefault()?
            .Trim()
            .ToLowerInvariant()
            ?? "en";

        var language =
            rawLanguage.StartsWith("ar")
            ? Language.Ar
            : Language.En;

        context.Items["Language"] = language;

        await next(context);
    }
}
