using Azure.Provisioning.AppContainers;
using Azure.Provisioning.Storage;
using Microsoft.AspNetCore.Mvc;
using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var entraValidAudience = builder.AddParameter("EntraValidAudience");
var entraValidAuthority = builder.AddParameter("EntraAuthority");
var containerEnv = builder.AddAzureContainerAppEnvironment("aca-env");



var database = builder.AddAzurePostgresFlexibleServer("postgres")
                    .RunAsContainer(postgres =>
                    {
                        postgres.WithHostPort(5434);
                        postgres.WithImageTag("17.4");
                        postgres.WithLifetime(ContainerLifetime.Persistent);
                        postgres.WithPgAdmin(pgAdmin =>
                    {
                        pgAdmin.WithHostPort(5050);
                        pgAdmin.WithLifetime(ContainerLifetime.Persistent);
                    });
                    })
                    .AddDatabase("HrsConnectionDb", "hrs");

var blobs = builder.AddAzureStorage("storage")
                    .ConfigureInfrastructure(infra =>
                    {
                        var resources = infra.GetProvisionableResources();
                        var storageAccount = resources.OfType<StorageAccount>().Single();
                        storageAccount.AllowBlobPublicAccess = true;
                    })
                .RunAsEmulator(storage =>
                {
                    storage.WithBlobPort(10000);
                    storage.WithDataVolume();
                    storage.WithLifetime(ContainerLifetime.Persistent);
                })
                .AddBlobs("Blobs");

var healthPort = 8081;

builder.AddProject<hrs_api>("hrs-api")
        .WithReference(database)
        .WaitFor(database)
        .WithReference(blobs)
        .WaitFor(blobs)
        .WithEnvironment(
            "Authentication__Schemes__Entra__Authority",
            entraValidAuthority
        )
        .WithEnvironment(
            "Authentication__Schemes__Entra__ValidAudience",
            entraValidAudience
        )
        .WithExternalHttpEndpoints()
        .PublishAsAzureContainerApp((infra, containerApp) =>
        {
            var container = containerApp.Template.Containers.Single().Value;

            container?.Probes.Add(new ContainerAppProbe
            {
                ProbeType = ContainerAppProbeType.Liveness,
                HttpGet = new ContainerAppHttpRequestInfo
                {
                    Path = "/health/alive",
                    Port = healthPort,
                    Scheme = ContainerAppHttpScheme.Http,

                },
                PeriodSeconds = 10
            });

            container?.Probes.Add(new ContainerAppProbe
            {
                ProbeType = ContainerAppProbeType.Readiness,
                HttpGet = new ContainerAppHttpRequestInfo
                {
                    Path = "/health/ready",
                    Port = healthPort,
                    Scheme = ContainerAppHttpScheme.Http,

                },
                PeriodSeconds = 10
            });

            containerApp.Template.Scale.MinReplicas = 0;
            containerApp.Template.Scale.MaxReplicas = 10;
        });
    

builder.Build().Run();
