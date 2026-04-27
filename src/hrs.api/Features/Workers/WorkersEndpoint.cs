using System;
using hrs.api.Features.Workers.GetWorker;
using Microsoft.VisualBasic;

namespace hrs.api.Features.Workers;

public static class WorkersEndpoint
{
    public static void MapWorkers(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/workers");

        group.MapAddWorker();
        group.MapGetWorkers();
        group.MapGetWorker();
    }
}
