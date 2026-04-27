using System;
using hrs.api.Features.Diagnostics.GetNodeInfo;
using Npgsql.Replication;

namespace hrs.api.Features.Diagnostics;

public static class DiagnosticsEndpoints
{
    public static void MapDiagnostics(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/diagnostics");
        group.MapGetNodeInfo();
    }

}
