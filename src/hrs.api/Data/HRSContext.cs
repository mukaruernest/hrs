using System;
using Microsoft.EntityFrameworkCore;
using hrs.api.Models;
using hrs.api.Features.Workers;
using hrs.api.Data.Configurations;

namespace hrs.api.Data;

public class HRSContext(DbContextOptions<HRSContext> options) : DbContext(options)
{
    public DbSet<WorkerModel> Workers => Set<WorkerModel>();
    public DbSet<LeaveHeaders> LeaveHeaders => Set<LeaveHeaders>();

    public DbSet<LeaveLines> LeaveLines => Set<LeaveLines>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(WorkerEntityConfiguration).Assembly);
    }

}
