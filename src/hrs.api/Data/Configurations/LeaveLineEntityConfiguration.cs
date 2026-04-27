using System;
using hrs.api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace hrs.api.Data.Configurations;

public class LeaveLineEntityConfiguration : IEntityTypeConfiguration<LeaveLines>
{
    public void Configure(EntityTypeBuilder<LeaveLines> builder)
    {
        builder.Property(leaveLine => leaveLine.LeaveLineId).UseIdentityAlwaysColumn().HasIdentityOptions(1000);

        // Define the relationship between LeaveLines and LeaveHeaders
        builder.HasOne(l => l.LeaveHeader)          // Each LeaveLine is related to one LeaveHeader
            .WithMany(h => h.LeaveLines)         // Each LeaveHeader can have many LeaveLines
            .HasForeignKey(l => l.LeaveHeaderId) // Use LeaveLines.LeaveHeaderId as the foreign key
            .HasPrincipalKey(h => h.LeaveId);    // Match it against LeaveHeaders.LeaveId (not the PK Id)


    }
}
