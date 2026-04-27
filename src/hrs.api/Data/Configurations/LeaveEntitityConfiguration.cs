using System;
using hrs.api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace hrs.api.Data.Configurations;

public class LeaveEntitityConfiguration : IEntityTypeConfiguration<LeaveHeaders>
{
    public void Configure(EntityTypeBuilder<LeaveHeaders> builder)
    {
        builder.Property(leave => leave.LeaveId).UseIdentityAlwaysColumn()
                                                .HasIdentityOptions(1000);


    }
}
