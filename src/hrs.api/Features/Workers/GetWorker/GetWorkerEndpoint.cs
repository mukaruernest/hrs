using System;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using hrs.api.Data;
using hrs.api.Models;
using hrs.api.Shared.Authorization;
using Microsoft.EntityFrameworkCore;


namespace hrs.api.Features.Workers.GetWorker;

public static class GetWorkerEndpoint
{
    public static void MapGetWorker(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{workerId}", async (int workerid, HRSContext hrsContext, ClaimsPrincipal user) =>
        {
            if (user?.Identity?.IsAuthenticated == false)
            {
                return Results.Unauthorized();
            }

            WorkerModel? worker = await hrsContext.Workers.SingleOrDefaultAsync(worker => worker.WorkerId == workerid);

            return worker is null ? Results.NotFound($"Worker {workerid} not found") : Results.Ok(new GetWorkerDto(
                worker.WorkerId.ToString(),
                worker.WorkerName,
                worker.WorkerEmail,
                worker.Gender,
                worker.ImageUri
            ));
        }).RequireAuthorization(Policies.Admin);
    }
}
