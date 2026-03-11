using StarterApp.ApiService.Auth.Contracts;
using Supabase;

namespace StarterApp.ApiService.Auth.Services;

internal sealed class AuthService(Client supabase)
{
    public async Task<AuthResponse?> RegisterAsync(SignupRequest request)
    {
        var session = await supabase.Auth.SignUp(request.Email, request.Password);
        if (session?.AccessToken == null) return null;

        return MapToResponse(session);
    }

    public async Task<AuthResponse?> AuthenticateAsync(LoginRequest request)
    {
        var session = await supabase.Auth.SignIn(request.Email, request.Password);
        if (session?.AccessToken == null) return null;

        return MapToResponse(session);
    }

    private static AuthResponse MapToResponse(Supabase.Gotrue.Session session) =>
        new(session.AccessToken!,
            session.RefreshToken!,
            session.User!.Email!,
            new List<string> { "User" });
}
