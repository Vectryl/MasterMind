public class ThemeMiddleware
{
    private readonly RequestDelegate _next;

    public ThemeMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Check for a "theme" cookie
        string theme = context.Request.Cookies["theme"] ?? "dark"; // Default to "dark"

        // Store theme in a global variable for the request
        context.Items["theme"] = theme;

        await _next(context);
    }
}

