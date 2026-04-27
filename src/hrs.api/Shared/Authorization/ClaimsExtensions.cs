using System;
using System.Security.Claims;

namespace hrs.api.Shared.Authorization;

public static class ClaimsExtensions
{
    public static void TransformScopeClaims(this ClaimsIdentity? identity, string sourceScopeClaimType)
    {
        var scopeClaim = identity?.FindFirst(sourceScopeClaimType);

        if (scopeClaim is null)
        {
            return;
        }

        var scopes = scopeClaim.Value.Split(' ');

        identity?.RemoveClaim(scopeClaim);

        identity?.AddClaims(
            scopes.Select(scope => new Claim(HrsClaimTypes.Scope, scope))
        );
    }

    public static void MapUserIdClaims(this ClaimsIdentity? identity, string sourceClaimType)
    {
        var sourceClaim = identity?.FindFirst(sourceClaimType);

        if (sourceClaim != null)
        {
            identity?.AddClaim(new Claim(HrsClaimTypes.UserId, sourceClaim.Value));
        }
    }

    public static void LogAllClaims(this ClaimsPrincipal principal, ILogger logger)
    {
        var claims = principal?.Claims;

        if (claims is null)
        {
            return;
        }
        foreach (var claim in claims)
        {
            logger.LogTrace("Claim: {ClaimType}, Value: {ClaimValue}", claim.Type, claim.Value);
        }
    }
}
