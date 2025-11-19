using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace Ecommerce.ProductService.Admin.Rest.Extensions;

public static class ServiceCollectionExtensions
{
    public static WebApplicationBuilder AddAuthenticationServices(this WebApplicationBuilder builder)
    {
        var jwtSection = builder.Configuration.GetSection("Jwt");
        var jwtKey = jwtSection["Key"];
        var jwtIssuer = jwtSection["Issuer"];
        var jwtAudience = jwtSection["Audience"];
        var jwtAuthority = jwtSection["Authority"]; // optional: e.g. "https://localhost:6001"

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = true;

                if (!string.IsNullOrWhiteSpace(jwtAuthority))
                {
                    // Authority-based discovery (preferred when using an identity server with JWKS)
                    options.Authority = jwtAuthority;
                    options.Audience = jwtAudience;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        // map role claim to the claim used by your identity server token
                        RoleClaimType = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"
                    };
                }
                else if (!string.IsNullOrWhiteSpace(jwtKey))
                {
                    // Symmetric key validation (HMAC). Requires the same secret used by the issuer.
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwtIssuer,

                        ValidateAudience = true,
                        ValidAudience = jwtAudience,

                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),

                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero,

                        RoleClaimType = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"
                    };
                }
                else
                {
                    throw new InvalidOperationException("JWT configuration missing: provide Jwt:Authority or Jwt:Key in configuration.");
                }

                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = ctx =>
                    {
                        var logger = ctx.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>()
                            .CreateLogger("JwtBearer");
                        logger.LogError(ctx.Exception, "JWT authentication failed");
                        return Task.CompletedTask;
                    }
                };
            });

        builder.Services.AddAuthorization(options =>
        {
            options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
        });

        return builder;
    }
}
