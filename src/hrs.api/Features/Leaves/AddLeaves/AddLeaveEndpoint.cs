using System;
using hrs.api.Data;
using hrs.api.Models;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;

namespace hrs.api.Features.Leaves.UpsertLeaves;

public static class UpsertLeaveEndpoint
{
    public static void MapAddLeaves(this IEndpointRouteBuilder app)
    {
        //PUT since we replacing whatever is there
        /// /Leaves/Guid
        app.MapPost("/", async (AddLeavesDtos addLeavesDtos, HRSContext dbContext, ILogger<Program> logger) =>
        {
            // var leave = await dbContext.LeaveHeaders.Include(leave => leave.LeaveLines) //include leavelines
            //                                         .FirstOrDefaultAsync(leave => leave.LeaveId == leaveId); //search for leave

            //var worker = await dbContext.Workers.FindAsync(workerId);

            var leave = new LeaveHeaders
            {
                WorkerId = addLeavesDtos.WorkerId,
                LeaveLines = addLeavesDtos.Leaves.Select(leaveLine => new LeaveLines
                {
                    LeaveApplicationDate = leaveLine.LeaveApplicationDate,
                    LeaveType = leaveLine.LeaveType,
                    LeaveStartDate = leaveLine.LeaveStartDate,
                    LeaveEndDate = leaveLine.LeaveEndDate

                }).ToList()
            };

            var worker = await dbContext.Workers.FirstOrDefaultAsync(worker => worker.WorkerId == leave.WorkerId);

            if (worker == null)
            {
                logger.LogInformation($"Worker {leave.WorkerId} does not exist");
                return Results.BadRequest();
            }

            dbContext.LeaveHeaders.Add(leave);

            await dbContext.SaveChangesAsync();

            return Results.Created();

        });

    }

}
