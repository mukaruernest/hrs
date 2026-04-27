using hrs.api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace hrs.api.Data.Configurations;

public class WorkerEntityConfiguration : IEntityTypeConfiguration<WorkerModel>
{
    public void Configure(EntityTypeBuilder<WorkerModel> builder)
    {
        builder.Property(worker => worker.WorkerName).HasMaxLength(50);
        builder.Property(worker => worker.WorkerId).UseIdentityAlwaysColumn().HasIdentityOptions(1000);

    }
}
