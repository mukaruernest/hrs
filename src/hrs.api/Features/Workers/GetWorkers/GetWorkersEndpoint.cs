using System;
using System.IdentityModel.Tokens.Jwt;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using Azure.Storage.Blobs.Models;
using hrs.api.Data;
using hrs.api.Features.Workers.GetWorkers;
using hrs.api.Shared.Authorization;
//using hrs.api.Shared.Cdn;
using Microsoft.EntityFrameworkCore;

namespace hrs.api.Features.Workers;

public static class GetWorkersEndpoint
{
    public static void MapGetWorkers(this IEndpointRouteBuilder app)
    {
        app.MapGet("/", async (HRSContext dbContext, ClaimsPrincipal user /*CdnUrlTransformer cdnUrlTransformer*/) =>
        {
            if (user?.Identity?.IsAuthenticated == false)
            {
                return Results.Unauthorized();
            }

            var currentUserId = user?.FindFirstValue(HrsClaimTypes.UserId) ?? user?.FindFirstValue(JwtRegisteredClaimNames.Email);

            if (string.IsNullOrEmpty(currentUserId))
            {
                return Results.Unauthorized();
            }

            var workers = await dbContext.Workers.Select(worker => new GetWorkersDto(
                worker.WorkerId.ToString(),
                worker.WorkerName,
                worker.WorkerEmail,
                worker.Gender,
                worker.ImageUri
            //cdnUrlTransformer.transformToCdnUrl(worker.ImageUri)
            )).ToListAsync();
            return Results.Ok(workers);
        }).RequireAuthorization(Policies.Admin);
    }
}



