using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using StarterApp.ApiService.Auth.Services;
using Supabase;

namespace StarterApp.ApiService.Auth;

internal static class AuthExtensions
{
    public static IServiceCollection AddAuthFeature(this IServiceCollection services, IConfiguration config)
    {
        var supabaseUrl = config["Supabase:Url"] ?? throw new ArgumentNullException(nameof(config),"Supabase URL missing");
        var supabaseKey = config["Supabase:PublicKey"] ?? throw new ArgumentNullException(nameof(config),"Supabase key missing");

        // Initialize the modern Supabase Client
        services.AddScoped(_ => new Client(supabaseUrl, supabaseKey, new SupabaseOptions
        {
            AutoRefreshToken = true,
        }));

        services.AddScoped<AuthService>();

        // Configure Asymmetric JWT Validation (RS256)
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                // Authority points to Supabase Auth which hosts the .well-known/jwks.json
                options.Authority = $"{supabaseUrl}/auth/v1";
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = $"{supabaseUrl}/auth/v1",
                    ValidateAudience = true,
                    ValidAudience = "authenticated",
                    ValidateLifetime = true,
                    // Automatically fetches and rotates public keys from JWKS
                    ValidateIssuerSigningKey = true,
                };
            });

        services.AddAuthorization();
        return services;
    }
}
