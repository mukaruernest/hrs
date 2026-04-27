using System;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;

namespace hrs.api.Shared.Authorization;

public static class AuthorizationExtension
{
    private const string ReadAllWriteAllScope = "ReadAllWriteAllScope";

    public static IHostApplicationBuilder AddHrsAuthentication(this IHostApplicationBuilder builder)
    {
        var authBuilder = builder.Services.AddAuthentication(Schemes.Entra);

        builder.Services.AddSingleton<EntraClaimsTransformer>();

        authBuilder.AddJwtBearer(Schemes.Entra, options =>
        {
            options.MapInboundClaims = false; //prevents .net core from automatically mapping inbound claims
            options.TokenValidationParameters.RoleClaimType = HrsClaimTypes.Roles;

            options.Events = new JwtBearerEvents
            {
                OnTokenValidated = context =>
                {
                    var transformer = context.HttpContext
                    .RequestServices
                    .GetRequiredService<EntraClaimsTransformer>();
                    transformer.Transform(context);

                    return Task.CompletedTask;
                }

            };

        });
        return builder;
    }

    public static IHostApplicationBuilder AddHrsAuthorization(this IHostApplicationBuilder builder)
    {
        builder.Services.AddAuthorizationBuilder().AddPolicy(Policies.Admin, authBuilder =>
        {
            authBuilder.RequireClaim("scope", ReadAllWriteAllScope);
            authBuilder.RequireRole(Roles.Admin);
        });

        return builder;
    }
}
