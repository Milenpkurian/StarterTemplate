namespace StarterApp.ApiService.Auth.Contracts;

internal sealed record AuthResponse(string AccessToken, string RefreshToken, string Email, List<string> Roles);
