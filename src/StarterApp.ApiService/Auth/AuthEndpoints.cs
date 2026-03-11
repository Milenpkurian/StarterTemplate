using StarterApp.ApiService.Auth.Contracts;
using StarterApp.ApiService.Auth.Services;
using Supabase;

namespace StarterApp.ApiService.Auth;

internal static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Authentication");

        group.MapPost("/signup", async (SignupRequest req, AuthService auth) =>
            await auth.RegisterAsync(req) is { } res ? Results.Ok(res) : Results.BadRequest());

        group.MapPost("/login", async (LoginRequest req, AuthService auth) =>
            await auth.AuthenticateAsync(req) is { } res ? Results.Ok(res) : Results.Unauthorized());
    }
}
