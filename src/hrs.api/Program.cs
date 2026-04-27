using Hrms.Api.Data;
using hrs.api.Data;
using hrs.api.Features.Workers;
using hrs.api.Shared.Authorization;
using Microsoft.AspNetCore.HttpLogging;
using hrs.Api.Shared.FileUpload;
using hrs.api.Shared.Cdn;
using Microsoft.Extensions.Azure;
using Azure.Identity;
using hrs.Api.Shared.Cors;
using hrs.api.Features.Leaves;
using hrs.api.Features.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

var credential = new DefaultAzureCredential(new DefaultAzureCredentialOptions
{
    ManagedIdentityClientId = builder.Configuration["AZURE_CLIENT_ID"]
});

builder.AddHRSNpgsql<HRSContext>("HrsConnectionDb", credential);

// var connectionString = builder.Configuration.GetConnectionString("HrsConnectionDb");
// builder.Services.AddNpgsql<HRSContext>(connectionString);

builder.Services.AddHttpLogging(options => { options.LoggingFields = HttpLoggingFields.All; }); // Enables HTTP request/response logging

builder.AddHrsAuthentication();
builder.AddHrsAuthorization();

builder.AddHrsCors();

builder.AddFileUploader(credential);
builder.Services.AddSingleton<CdnUrlTransformer>();
builder.Services.AddSingleton<AzureEventSourceLogForwarder>();

Console.WriteLine(builder.Environment.EnvironmentName);

var app = builder.Build();

app.MapWorkers();
app.MapLeaves();
app.MapDiagnostics();
app.MapDefaultEndpoints();

app.UseHttpLogging();
await app.MigrateDbAsync();

app.Run();

