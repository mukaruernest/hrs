using System;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using hrs.api.Data;
using hrs.api.Models;
using hrs.api.Shared.Authorization;
using Microsoft.AspNetCore.Mvc;
using hrs.api.Features.Workers.Constanst;
using hrs.Api.Shared.FileUpload;
using Microsoft.EntityFrameworkCore;
namespace hrs.api.Features.Workers;

public static class AddWorkersEndpoint
{
    public const string DefaultImageUri = "https://placehold.co/100";
    public static void MapAddWorker(this IEndpointRouteBuilder app)
    {
        app.MapPost("/", async ([FromForm] AddWorkerDto addWorkerDto, HRSContext dbContext, ILogger<Program> logger, ClaimsPrincipal user, FileUploader fileUploader) =>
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

            var imageUri = DefaultImageUri;

            if (addWorkerDto.ImageFile is not null)
            {
                var fileUploadResult = await fileUploader.UploadFileAsync(
                    addWorkerDto.ImageFile,
                    StorageNames.HrsImagesFolder
                );

                if (!fileUploadResult.IsSucess)
                {
                    return Results.BadRequest(new { message = fileUploadResult.ErrorMessage });
                }

                imageUri = fileUploadResult.FileUrl;
            }

            var lastWorkerId = 0;

            if (await dbContext.Workers.AnyAsync())
            {
                lastWorkerId = await dbContext.Workers.Select(worker => worker.WorkerId).MaxAsync();

            }

            var worker = new WorkerModel
            {

                ///WorkerId = addWorkerDto.WorkerId,
                WorkerName = addWorkerDto.WorkerName,
                WorkerEmail = addWorkerDto.WorkerEmail,
                Gender = addWorkerDto.Gender,
                IsDeleted = false,
                ImageUri = imageUri!
            };

            var existingEmail = await dbContext.Workers.FirstOrDefaultAsync(w => w.WorkerEmail == worker.WorkerEmail);

            if (existingEmail != null)
            {
                logger.LogInformation($"Email {worker.WorkerEmail} already exist. Please use another email");
                return Results.BadRequest();
            }

            dbContext.Add(worker);
            await dbContext.SaveChangesAsync();

            logger.LogInformation($"Worker {worker.WorkerId} has been addedd successfully");

            return Results.Ok(addWorkerDto);

        }).DisableAntiforgery()
        .RequireAuthorization(Policies.Admin);
    }
}
