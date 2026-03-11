namespace StarterApp.ApiService.Auth.Models;

internal record AuthResponse(string AccessToken, string RefreshToken, string Email);
