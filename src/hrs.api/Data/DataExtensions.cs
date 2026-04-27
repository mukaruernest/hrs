using System;
using Azure.Core;
using hrs.api.Data;
using Microsoft.EntityFrameworkCore;

namespace Hrms.Api.Data;

public static class DataExtensions
{
	private const string postgreSQLScope = "https://ossrdbms-aad.database.windows.net/.default";
	public static async Task MigrateDbAsync(this WebApplication app)
	{
		using var scope = app.Services.CreateScope();
		HRSContext dbContext = scope.ServiceProvider.GetRequiredService<HRSContext>();

		await dbContext.Database.MigrateAsync();
		app.Logger.LogInformation(18, "Database migrated successfully");

	}

	public static WebApplicationBuilder AddHRSNpgsql<TContext>(this WebApplicationBuilder builder, string connectionStringName, TokenCredential credential) where TContext : DbContext
	{		
		if(builder.Environment.IsProduction())
		{
			builder.AddAzureNpgsqlDbContext<TContext>(
				connectionStringName,
				settings => settings.Credential = credential
			);
		}
		else
		{
			builder.AddAzureNpgsqlDbContext<TContext>(connectionStringName); //for local development we use it as is
		}
		return builder;
	}
}
