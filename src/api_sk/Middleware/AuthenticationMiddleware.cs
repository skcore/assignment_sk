namespace api_sk.Middleware;

public class AuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private const string AuthHeader = "Authorization";
    private readonly string _authToken;
    public AuthenticationMiddleware(RequestDelegate next, IConfiguration configuration)
    {
        _next = next;
        _authToken = configuration["SKAuth:api-key"] ?? throw new ArgumentNullException(nameof(configuration), "API key is not configured.");
    }
    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value?.ToLower();

        if (path != null &&
            (path.StartsWith("/swagger") ||
             path.StartsWith("/health")))
            //|| path.StartsWith("/api"))  /*this is for testing */
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.ContainsKey(AuthHeader))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Unauthorized");
            return;
        }

        var authHeader = context.Request.Headers[AuthHeader].ToString();

        if (string.IsNullOrWhiteSpace(_authToken) ||
            !string.Equals(_authToken, authHeader))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Invalid API key.");
            return;
        }

        await _next(context);
    }
}

