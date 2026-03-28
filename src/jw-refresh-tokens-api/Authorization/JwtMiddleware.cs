namespace jw_refresh_tokens_api.Authorization;

using jw_refresh_tokens_api.Helpers;
using jw_refresh_tokens_api.Services;
using Microsoft.Extensions.Options;

public class JwtMiddleware
{
    private readonly RequestDelegate _next;
    private readonly AppSettings _appSettings;

    public JwtMiddleware(RequestDelegate next, IOptions<AppSettings> appSettings)
    {
        _next = next;
        _appSettings = appSettings.Value;
    }

    public async Task Invoke(HttpContext context, IUserService userService, IJwtUtils jwtUtils)
    {
        var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        int? userId;

        if (context.Request.Path == "/users/refresh-token")
        {
            userId = jwtUtils.ValidateJwtToken(token!, validateLifetime: false);
        }
        else
        {
            userId = jwtUtils.ValidateJwtToken(token!);
        }

        if (userId != null)
        {
            // attach user to context on successful jwt validation
            context.Items["User"] = userService.GetById(userId.Value);
        }

        await _next(context);
    }
}