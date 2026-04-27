using System;
using hrs.api.Features.Leaves.UpsertLeaves;

namespace hrs.api.Features.Leaves;

public static class LeavesEndpoints
{

    public static void MapLeaves(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/leaves/api");

        group.MapAddLeaves();
    }

}
