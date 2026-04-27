using System;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace hrs.api.Shared.Authorization;

public class EntraClaimsTransformer(ILogger<EntraClaimsTransformer> logger)
{
    private const string ScopeClaimType = "scp";
    private const string OidClaimType = "oid";
    public void Transform(TokenValidatedContext context)
    {
        var identity = context.Principal?.Identity as ClaimsIdentity;

        identity?.TransformScopeClaims(ScopeClaimType);
        identity?.MapUserIdClaims(OidClaimType);
        context.Principal?.LogAllClaims(logger);
    }
}
